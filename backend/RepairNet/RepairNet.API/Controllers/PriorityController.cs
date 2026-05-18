using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriorityController : ControllerBase
    {
        private readonly MyDbContext _context;

        public PriorityController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LookupDto>>> GetAll()
        {
            var list = await _context.Priority
                .AsNoTracking()
                .OrderBy(p => p.SortOrder)
                .Select(p => new LookupDto { Id = p.Id, Name = p.Name })
                .ToListAsync();

            return Ok(list);
        }
    }
}
