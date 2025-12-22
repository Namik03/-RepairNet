using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.DTOs;
using RepairNet.API.Models;
using RepairNet.API.Services;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly MyDbContext _db;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(MyDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        dto.Email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email i password su obavezni.");

        // provjera da email nije već zauzet
        var exists = await _db.User.AnyAsync(u => u.Email.ToLower() == dto.Email);
        if (exists) return BadRequest("Email je već registrovan.");

        // PhoneNumber je int u modelu -> mora biti samo broj
        int phone = 0;
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber) && !int.TryParse(dto.PhoneNumber, out phone))
            return BadRequest("PhoneNumber mora biti broj (samo cifre), jer je u bazi int.");

        var user = new User
        {
            FirstName = dto.FirstName ?? "",
            LastName = dto.LastName ?? "",
            Email = dto.Email,

            PhoneNumber = phone,
            ProfilImagePath = dto.ProfilImagePath ?? (byte)0,

            Status = true,
            CreatedAt = DateTime.UtcNow,

            RoleId = dto.RoleId,
            DefaultBuildingId = dto.DefaultBuildingId
        };

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.User.Add(user);
        await _db.SaveChangesAsync();

        var token = _tokenService.CreateToken(user);

        return Ok(new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        var user = await _db.User.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
        if (user == null) return Unauthorized("Neispravni kredencijali.");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password ?? "");
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Neispravni kredencijali.");

        if (!user.Status)
            return Unauthorized("Korisnik je deaktiviran.");

        var token = _tokenService.CreateToken(user);

        return Ok(new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token
        });
    }
}
