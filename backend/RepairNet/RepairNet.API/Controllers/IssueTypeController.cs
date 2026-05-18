using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueTypeController : ControllerBase
    {
        private readonly MyDbContext _context;

        public IssueTypeController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LookupDto>>> GetAll()
        {
            var list = await _context.IssueType
                .AsNoTracking()
                .OrderBy(i => i.Name)
                .Select(i => new LookupDto { Id = i.Id, Name = i.Name })
                .ToListAsync();

            return Ok(list);
        }
    }
}
