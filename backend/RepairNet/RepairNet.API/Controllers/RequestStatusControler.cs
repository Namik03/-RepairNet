using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RequestStatusControler : ControllerBase
    {
        private readonly MyDbContext _context;

        public RequestStatusControler(MyDbContext context) 
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<LookupDto>>> GetAll()
        {
            var list = await _context.RequestStatus
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .Select(s => new LookupDto { Id = s.Id, Name = s.Name })
                .ToListAsync();

            return Ok(list);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RequestStatusDto>> GetRequestStatus(int id)
        {
            var request = await _context.RequestStatus.FindAsync(id);

            if (request == null)
                return NotFound();

            return Ok(new RequestStatusDto
            {
                Id = request.Id,
                Name = request.Name,
                Order = request.Order,
            });

        }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpPost]
        public async Task<ActionResult<RequestStatusDto>> CreateRequestStatus([FromBody] CreateRequestStatusDto dto)
            {
                var request = new Models.RequestStatus 
                { 
                  Name = dto.Name,
                  Order = dto.Order,
                };
                _context.RequestStatus.Add(request);
                await _context.SaveChangesAsync();

            var result = new RequestStatusDto
            {
                Id = request.Id,
                Name = request.Name,
                Order = request.Order,
            };
            return CreatedAtAction(nameof(GetRequestStatus), new { Id = result.Id }, result);

            }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRequestStatusDto(int id, UpdateRequestStatusDto dto)
        {
            if (id is >= 1 and <= 4)
                return Conflict("Built-in lifecycle statuses cannot be changed.");
            var request = await _context.RequestStatus.FindAsync(id);

            if (request == null) 
                return NotFound();

            request.Name = dto.Name;
            request.Order = dto.Order;

            await _context.SaveChangesAsync();

            var result = new RequestStatusDto
            { 
                Id = request.Id,
                Name = request.Name,
                Order = request.Order,
            };
            return Ok(result);
        }

        [Authorize(Policy = "AdministratorOnly")]
        [HttpDelete]
        public async Task<ActionResult> DeleteRequestStatus(int id)
        {
            if (id is >= 1 and <= 4)
                return Conflict("Built-in lifecycle statuses cannot be deleted.");
            var request = await _context.RequestStatus.FindAsync(id);
            if(request == null) 
                return NotFound();

            _context.RequestStatus.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();

        }

    }
}
