using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
            var list = await _context.Building
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .Select(b => new LookupDto { Id = b.Id, Name = b.Name })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BuildingDto>> GetBuilding(int id)
        {
            var building = await _context.Building.FindAsync(id);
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

        [HttpPost]
        public async Task<ActionResult<BuildingDto>> CreateBuilding([FromBody]CreateBuildingDto dto)
        {
            var building = new Models.Building
            {
                Name = dto.Name,
                Address = dto.Address,
                City = dto.City,
                ZipCode = dto.ZipCode,
                ManagerId = dto.ManagerId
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

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBuilding(int id, UpdateBuildingDto dto)
        {
            var building = await _context.Building.FindAsync(id);

            if (building == null)
                return NotFound();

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
