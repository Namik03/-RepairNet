using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using Microsoft.AspNetCore.Authorization;
using RepairNet.API.Security;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BuildingsController : ControllerBase
    {
        public readonly MyDbContext _context;

        public BuildingsController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LookupDto>>> GetAll()
        {
            var query = _context.Building.AsNoTracking().AsQueryable();
            var userId = User.GetUserId();
            if (User.IsInRole(RoleNames.Manager)) query = query.Where(b => b.ManagerId == userId);
            else if (User.IsInRole(RoleNames.Tenant)) query = query.Where(b => _context.User.Any(u => u.Id == userId && u.DefaultBuildingId == b.Id));
            else if (User.IsInRole(RoleNames.Contractor)) query = query.Where(b => _context.RequestAssignemnt.Any(a => a.Worker.UserId == userId && (a.IsActive || a.AcceptedAt != null) && a.Request.BuildingId == b.Id));
            var list = await query
                .OrderBy(b => b.Name)
                .Select(b => new LookupDto { Id = b.Id, Name = b.Name })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BuildingDto>> GetBuilding(int id)
        {
            var query = _context.Building.AsNoTracking().Where(b => b.Id == id);
            var userId = User.GetUserId();
            if (User.IsInRole(RoleNames.Manager)) query = query.Where(b => b.ManagerId == userId);
            else if (User.IsInRole(RoleNames.Tenant)) query = query.Where(b => _context.User.Any(u => u.Id == userId && u.DefaultBuildingId == b.Id));
            else if (User.IsInRole(RoleNames.Contractor)) query = query.Where(b => _context.RequestAssignemnt.Any(a => a.Worker.UserId == userId && (a.IsActive || a.AcceptedAt != null) && a.Request.BuildingId == b.Id));
            var building = await query.SingleOrDefaultAsync();
            if (building == null) 
                return NotFound();

            var result = new BuildingDto
            {
                Id = building.Id,
                Name = building.Name,
                Address = building.Address,
                City = building.City,
                ZipCode = building.ZipCode,
            };
            return Ok(result);
        }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpPost]
        public async Task<ActionResult<BuildingDto>> CreateBuilding([FromBody]CreateBuildingDto dto)
        {
            if (!await _context.User.AnyAsync(u => u.Id == dto.ManagerId && u.RoleId == RoleNames.ManagerId && u.Status))
                return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["managerId"] = ["Select an active manager account."] }));
            var building = new Models.Building
            {
                Name = dto.Name,
                Address = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                ManagerId = dto.ManagerId,
                CreatedAt = DateTime.UtcNow,
                YearBuilt = DateTime.UtcNow
            };
            _context.Building.Add(building);
            await _context.SaveChangesAsync();

            var result = new BuildingDto
            {
                Id= building.Id,
                Name = building.Name,
                Address = building.Address,
                City = building.City,
                ZipCode = building.ZipCode,
                ManagerId = dto.ManagerId
            };
            return CreatedAtAction(nameof(GetBuilding), new { Id = building.Id }, result);

        }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBuilding(int id, UpdateBuildingDto dto)
        {
            var building = await _context.Building.FindAsync(id);

            if (building == null)
                return NotFound();
            if (!await _context.User.AnyAsync(u => u.Id == dto.ManagerId && u.RoleId == RoleNames.ManagerId && u.Status))
                return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]> { ["managerId"] = ["Select an active manager account."] }));

            building.Name = dto.Name;
            building.Address = dto.Address;
            building.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();

            var result = new BuildingDto
            {
                Id = building.Id,
                Name = building.Name,
                Address = building.Address,
                ManagerId = dto.ManagerId,

            };
            return Ok(result);
          
        }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpDelete]
        public async Task<IActionResult> DeketeBuilding(int id)
        {
            var building = await _context.Building.FindAsync(id);
            if(building == null)
                return NotFound();
            _context.Building.Remove(building);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
