using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.Models;
using RepairNet.API.Security;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdministratorOnly")]
public class UserController : ControllerBase
{
    private readonly MyDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();
    public UserController(MyDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers() => Ok(await _db.User.AsNoTracking().Include(u => u.Role)
        .OrderBy(u => u.LastName).Select(ToDto()).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _db.User.AsNoTracking().Include(u => u.Role).Where(u => u.Id == id).Select(ToDto()).SingleOrDefaultAsync();
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (dto.FirstName.Trim().Length < 2 || dto.LastName.Trim().Length < 2)
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["name"] = ["First and last name must contain at least two non-space characters."] }));
        if (!dto.Password.Any(char.IsUpper) || !dto.Password.Any(char.IsLower) || !dto.Password.Any(char.IsDigit))
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["password"] = ["Password must contain upper-case, lower-case and numeric characters."] }));
        if (await _db.User.AnyAsync(u => u.Email == email)) return Conflict(new ProblemDetails { Title = "Email already registered" });
        if (!await _db.Role.AnyAsync(r => r.RoleId == dto.RoleId)) return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["roleId"] = ["Role does not exist."] }));
        if (dto.DefaultBuildingId.HasValue && !await _db.Building.AnyAsync(b => b.Id == dto.DefaultBuildingId)) return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["defaultBuildingId"] = ["Building does not exist."] }));
        if (dto.RoleId == RoleNames.ContractorId && (!dto.ContractorId.HasValue || !await _db.Contractor.AnyAsync(c => c.Id == dto.ContractorId))) return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["contractorId"] = ["A valid contractor is required for contractor accounts."] }));

        var user = new User { FirstName = dto.FirstName.Trim(), LastName = dto.LastName.Trim(), Email = email, PhoneNumber = dto.PhoneNumber?.Trim(), RoleId = dto.RoleId, DefaultBuildingId = dto.DefaultBuildingId, Status = true, CreatedAt = DateTime.UtcNow };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.User.Add(user);
        try
        {
            await _db.SaveChangesAsync();
            if (dto.RoleId == RoleNames.ContractorId)
                _db.ContractorWorker.Add(new ContractorWorker { ContractorId = dto.ContractorId!.Value, UserId = user.Id, FirstName = user.FirstName, LastName = user.LastName, Phone = user.PhoneNumber, Email = user.Email, Specialization = dto.Specialization?.Trim() ?? "General", IsActive = true, CreatedAt = DateTime.UtcNow });
            if (dto.RoleId == RoleNames.TenantId && dto.UnitId.HasValue)
            {
                var unit = await _db.Unit.SingleOrDefaultAsync(u => u.Id == dto.UnitId && u.BuildingId == dto.DefaultBuildingId && u.OccupantId == null);
                if (unit is null)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["unitId"] = ["Unit is invalid or already occupied."] }));
                }
                unit.OccupantId = user.Id;
            }
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return Conflict(new ProblemDetails { Title = "Account conflict", Detail = "Email or related account data already exists." });
        }
        user.Role = await _db.Role.FindAsync(user.RoleId) ?? null!;
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, Map(user));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
    {
        var user = await _db.User.Include(u => u.Role).SingleOrDefaultAsync(u => u.Id == id);
        if (user is null) return NotFound();
        if (id == User.GetUserId() && (!dto.Status || dto.RoleId != RoleNames.AdministratorId)) return Conflict(new ProblemDetails { Title = "Self-lockout prevented" });
        if (dto.RoleId != user.RoleId) return Conflict(new ProblemDetails { Title = "Role change requires provisioning", Detail = "Create role-linked accounts through the provisioning workflow so contractor and tenant relationships remain valid." });
        if (dto.DefaultBuildingId.HasValue && !await _db.Building.AnyAsync(b => b.Id == dto.DefaultBuildingId)) return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["defaultBuildingId"] = ["Building does not exist."] }));
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.User.AnyAsync(u => u.Id != id && u.Email == email)) return Conflict(new ProblemDetails { Title = "Email already registered" });
        user.FirstName = dto.FirstName.Trim(); user.LastName = dto.LastName.Trim(); user.Email = email;
        user.PhoneNumber = dto.PhoneNumber?.Trim(); user.Status = dto.Status; user.RoleId = dto.RoleId; user.DefaultBuildingId = dto.DefaultBuildingId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static System.Linq.Expressions.Expression<Func<User, UserDto>> ToDto() => u => new UserDto { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, Email = u.Email, PhoneNumber = u.PhoneNumber, Status = u.Status, RoleId = u.RoleId, Role = u.Role.Name, DefaultBuildingId = u.DefaultBuildingId };
    private static UserDto Map(User u) => new() { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName, Email = u.Email, PhoneNumber = u.PhoneNumber, Status = u.Status, RoleId = u.RoleId, Role = u.Role.Name, DefaultBuildingId = u.DefaultBuildingId };
}

[ApiController]
[Route("api/membership")]
[Authorize(Policy = "ManagerOnly")]
public class MembershipController : ControllerBase
{
    private readonly MyDbContext _db;
    public MembershipController(MyDbContext db) => _db = db;

    [HttpPut("tenants/{tenantId:int}")]
    public async Task<IActionResult> SetTenantMembership(int tenantId, MembershipDto dto)
    {
        var managerId = User.GetUserId();
        var building = await _db.Building.SingleOrDefaultAsync(b => b.Id == dto.BuildingId);
        if (building is null) return NotFound();
        if (!User.IsInRole(RoleNames.Administrator) && building.ManagerId != managerId) return Forbid();
        var tenant = await _db.User.SingleOrDefaultAsync(u => u.Id == tenantId && u.RoleId == RoleNames.TenantId);
        var unit = await _db.Unit.SingleOrDefaultAsync(u => u.Id == dto.UnitId && u.BuildingId == dto.BuildingId);
        if (tenant is null || unit is null) return NotFound();
        if (!User.IsInRole(RoleNames.Administrator) && tenant.DefaultBuildingId != dto.BuildingId) return Forbid();
        if (unit.OccupantId.HasValue && unit.OccupantId != tenantId) return Conflict(new ProblemDetails { Title = "Unit already occupied" });
        var oldUnits = await _db.Unit.Where(u => u.OccupantId == tenantId && u.Id != unit.Id).ToListAsync();
        foreach (var old in oldUnits) old.OccupantId = null;
        unit.OccupantId = tenantId;
        tenant.DefaultBuildingId = dto.BuildingId;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
