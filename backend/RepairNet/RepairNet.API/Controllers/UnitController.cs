using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly MyDbContext _context;

        public UnitController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LookupDto>>> GetAll([FromQuery] int? buildingId)
        {
            var query = _context.Unit.AsNoTracking().AsQueryable();

            if (buildingId.HasValue)
                query = query.Where(u => u.BuildingId == buildingId.Value);

            var list = await query
                .OrderBy(u => u.UnitNumber)
                .Select(u => new LookupDto { Id = u.Id, Name = "Unit " + u.UnitNumber })
                .ToListAsync();

            return Ok(list);
        }
    }
}
