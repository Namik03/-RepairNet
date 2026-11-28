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

            var userId = User.GetUserId();
            if (User.IsInRole(RoleNames.Tenant)) query = query.Where(u => u.OccupantId == userId || u.OwnerId == userId);
            else if (User.IsInRole(RoleNames.Manager)) query = query.Where(u => u.Building.ManagerId == userId);
            else if (User.IsInRole(RoleNames.Contractor)) query = query.Where(u => _context.RequestAssignemnt.Any(a => a.Worker.UserId == userId && (a.IsActive || a.AcceptedAt != null) && a.Request.UnitId == u.Id));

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
