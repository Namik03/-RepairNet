using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestStatusControler : ControllerBase
    {
        private readonly MyDbContext _context;

        public RequestStatusControler(MyDbContext context) 
        {
            _context = context;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<RequestStatusDto>>> GetRequestStatus()
        {
            var requests = await _context.RequestStatuse
               .Select(r => new RequestStatusDto
               {
                   Id = r.Id,
                   Name = r.Name,
                   Order = r.Order,
               })
               .ToListAsync();

            return Ok(requests);

        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RequestStatusDto>> GetRequestStatus(int id)
        {
            var request = await _context.RequestStatuse.FindAsync(id);

            if (request == null)
                return NotFound();

            return Ok(new RequestStatusDto
            {
                Id = request.Id,
                Name = request.Name,
                Order = request.Order,
            });

        }

        [HttpPost]
        public async Task<ActionResult<RequestStatusDto>> CreateRequestStatus([FromBody] CreateRequestStatusDto dto)
            {
                var request = new Models.RequestStatus 
                { 
                  Name = dto.Name,
                  Order = dto.Order,
                };
                _context.RequestStatuse.Add(request);
                await _context.SaveChangesAsync();

            var result = new RequestStatusDto
            {
                Id = request.Id,
                Name = request.Name,
                Order = request.Order,
            };
            return CreatedAtAction(nameof(GetRequestStatus), new { Id = result.Id }, result);

            }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRequestStatusDto(int id, UpdateRequestStatusDto dto)
        {
            var request = await _context.RequestStatuse.FindAsync(id);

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

        [HttpDelete]
        public async Task<ActionResult> DeleteRequestStatus(int id)
        {
            var request = await _context.RequestStatuse.FindAsync(id);
            if(request == null) 
                return NotFound();

            _context.RequestStatuse.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();

        }

    }
}
