using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.Models;
using RepairNet.API.Security;
using RepairNet.API.Services;
using System.Data;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly MyDbContext _db;
    private readonly TokenService _tokens;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(MyDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [AllowAnonymous]
    [HttpGet("registration-options")]
    public async Task<IActionResult> RegistrationOptions()
    {
        var buildings = await _db.Building.AsNoTracking().OrderBy(b => b.Name)
            .Select(b => new
            {
                b.Id,
                b.Name,
                Units = _db.Unit.Where(u => u.BuildingId == b.Id && u.OccupantId == null)
                    .OrderBy(u => u.UnitNumber).Select(u => new { u.Id, Name = "Unit " + u.UnitNumber }).ToList()
            }).ToListAsync();
        return Ok(buildings);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var firstName = dto.FirstName.Trim();
        var lastName = dto.LastName.Trim();
        if (firstName.Length < 2 || lastName.Length < 2)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["name"] = ["First and last name must contain at least two non-space characters."] }));
        if (!dto.Password.Any(char.IsUpper) || !dto.Password.Any(char.IsLower) || !dto.Password.Any(char.IsDigit))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["password"] = ["Password must contain upper-case, lower-case and numeric characters."] }));

        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await _db.User.AnyAsync(u => u.Email == email))
            return Conflict(new ProblemDetails { Title = "Email already registered", Detail = "Use a different email address or sign in." });

        var unit = await _db.Unit.FirstOrDefaultAsync(u => u.Id == dto.UnitId && u.BuildingId == dto.DefaultBuildingId);
        if (unit is null)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["unitId"] = ["The selected unit does not belong to the selected building."] }));
        if (unit.OccupantId is not null)
            return Conflict(new ProblemDetails { Title = "Unit is already occupied", Detail = "Ask the building manager to update membership." });

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim(),
            Status = true,
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleNames.TenantId,
            DefaultBuildingId = dto.DefaultBuildingId
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        _db.User.Add(user);

        try
        {
            await _db.SaveChangesAsync();
            unit.OccupantId = user.Id;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return Conflict(new ProblemDetails { Title = "Registration conflict", Detail = "The email or unit was claimed concurrently. Refresh and try again." });
        }

        user.Role = await _db.Role.FindAsync(RoleNames.TenantId) ?? new Role { RoleId = RoleNames.TenantId, Name = RoleNames.Tenant };
        return Ok(CreateResponse(user));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.User.Include(u => u.Role).SingleOrDefaultAsync(u => u.Email == email);
        if (user is null || !user.Status)
            return Unauthorized(new ProblemDetails { Title = "Invalid credentials", Detail = "The email or password is incorrect, or the account is disabled." });

        PasswordVerificationResult verification;
        try
        {
            verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        }
        catch (FormatException)
        {
            verification = PasswordVerificationResult.Failed;
        }

        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized(new ProblemDetails { Title = "Invalid credentials", Detail = "The email or password is incorrect." });
        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);
            await _db.SaveChangesAsync();
        }

        return Ok(CreateResponse(user));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthResponseDto>> Me()
    {
        var user = await _db.User.Include(u => u.Role).SingleOrDefaultAsync(u => u.Id == User.GetUserId() && u.Status);
        if (user is null) return Unauthorized();
        return Ok(CreateResponse(user));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var userId = User.GetUserId();
        var profile = await _db.User.AsNoTracking().Where(u => u.Id == userId).Select(u => new ProfileDto
        {
            UserId = u.Id, FirstName = u.FirstName, LastName = u.LastName, Email = u.Email,
            PhoneNumber = u.PhoneNumber, Role = u.Role.Name, BuildingId = u.DefaultBuildingId,
            BuildingName = u.DefaultBuilding != null ? u.DefaultBuilding.Name : null,
            UnitNumber = _db.Unit.Where(unit => unit.OccupantId == u.Id || unit.OwnerId == u.Id).Select(unit => unit.UnitNumber).FirstOrDefault(),
            ContractorName = _db.ContractorWorker.Where(worker => worker.UserId == u.Id).Select(worker => worker.Contractor.Name).FirstOrDefault(),
            Specialization = _db.ContractorWorker.Where(worker => worker.UserId == u.Id).Select(worker => worker.Specialization).FirstOrDefault()
        }).SingleAsync();
        return Ok(profile);
    }

    private AuthResponseDto CreateResponse(User user)
    {
        var token = _tokens.CreateToken(user);
        return new AuthResponseDto
        {
            UserId = user.Id, Email = user.Email, FirstName = user.FirstName, LastName = user.LastName,
            Role = user.Role.Name, RoleId = user.RoleId, DefaultBuildingId = user.DefaultBuildingId,
            Token = token.Token, ExpiresAt = token.ExpiresAt
        };
    }
}
