using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using RepairNet.API.Models;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceRequestController : ControllerBase
    {
        private readonly MyDbContext _context;

        public MaintenanceRequestController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenanceRequestDto>>> GetRequests(
        [FromQuery] int? buildingId,
        [FromQuery] int? statusId,
        [FromQuery] string? search)
        {
            var query = _context.MaintenanceRequest
                 .AsNoTracking()
                 .Include(r => r.Building)
                 .Include(r => r.Unit.Building)
                 .Include(r => r.Status)
                 .Include(r => r.IssueType)
                 .Include(r => r.Priority)
                 .Include(r => r.CreatedBy)
                 .AsQueryable();

            if (buildingId.HasValue)
                query = query.Where(r => r.BuildingId == buildingId.Value);

            if (statusId.HasValue)
                query = query.Where(r => r.StatusId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(r =>
                r.Title.ToLower().Contains(s) ||
                r.Description.ToLower().Contains(s) ||
                (r.Unit != null && r.Unit.UnitNumber.ToString().Contains(s)) ||
                r.Building.Name.ToLower().Contains(s) ||
                r.IssueType.Name.ToLower().Contains(s));
            }

            var data = await query
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new MaintenanceRequestDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    BuildingName = r.Building.Name,
                    UnitNumber = r.Unit.UnitNumber,
                    StatusName = r.Status.Name,
                    PriorityName = r.Priority.Name,
                    CreatedAt = r.CreatedAt,
                    CreatedByName = r.CreatedBy != null ? (r.CreatedBy.FirstName + " " + r.CreatedBy.LastName) : null,
                    IssueTypeName = r.IssueType.Name,
                   

                }).ToListAsync();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMaintenanceRequest dto)
        {
            var request = new MaintenanceRequest
            {
                Title = dto.Title,
                Description = dto.Description,
                BuildingId = dto.BuildingId,
                UnitId = dto.UnitId,
                StatusId = dto.StatusId,
                PriorityId = dto.PriorityId,
                IssueTypeId = dto.IssueTypeId,
                CreatedById = dto.CreatedById,
                CreatedAt = DateTime.UtcNow
            };

            _context.MaintenanceRequest.Add(request);
            await _context.SaveChangesAsync();
            return Ok(new { id = request.Id });

        }
    }
}
