using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.Models;

namespace RepairNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdministratorOnly")]
public class ContractorsController : ControllerBase
{
    private readonly MyDbContext _db;
    public ContractorsController(MyDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContractorDto>>> GetAll() => Ok(await _db.Contractor.AsNoTracking().OrderBy(c => c.Name)
        .Select(c => new ContractorDto { Id = c.Id, Name = c.Name, ContactPerson = c.ContactPerson, Phone = c.Phone, Email = c.Email, Address = c.Address, Notes = c.Notes }).ToListAsync());

    [HttpPost]
    public async Task<ActionResult<ContractorDto>> Create(CreateContractorDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email)) return ValidationProblem();
        var contractor = new Contractor { Name = dto.Name.Trim(), ContactPerson = dto.ContactPerson.Trim(), Phone = dto.Phone, Email = dto.Email.Trim().ToLowerInvariant(), Address = dto.Address?.Trim(), Notes = dto.Notes?.Trim(), CreatedAt = DateTime.UtcNow };
        _db.Contractor.Add(contractor);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = contractor.Id }, new ContractorDto { Id = contractor.Id, Name = contractor.Name, ContactPerson = contractor.ContactPerson, Phone = contractor.Phone, Email = contractor.Email, Address = contractor.Address, Notes = contractor.Notes });
    }
}
