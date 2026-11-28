using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairNet.API.Context;
using RepairNet.API.Dtos;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;

namespace RepairNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdministratorOnly")]
    public class RolesController : ControllerBase
    {
        private readonly MyDbContext _context;

        public RolesController(MyDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<RoleDto>>> GetRoles()
        {
            var roles = await _context.Role
                .Select(r => new RoleDto
                {
                    Id = r.RoleId,
                    Name = r.Name,

                })
                .ToListAsync();
            return Ok(roles);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDto>> GetRole(int id)
        {
            var role = await _context.Role.FindAsync(id);

            if (role == null)
                return NotFound();

            var result = new RoleDto
            {
                Id = role.RoleId,
                Name = role.Name,
            };

            return Ok(result);

        }


        [HttpPost]
        public async Task<ActionResult<RoleDto>> CreateRole([FromBody] CreateRoleDto dto)
        {
            var role = new Models.Role
            {

                Name = dto.Name,

            };

            _context.Role.Add(role);
            await _context.SaveChangesAsync();

            var result = new RoleDto
            {
                Id = role.RoleId,
                Name = role.Name,
            };

            return CreatedAtAction(nameof(GetRole), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRole(int id, UpdateRoleDto dto)
        {
            if (id is >= 1 and <= 4)
                return Conflict("Built-in RepairNet roles cannot be renamed.");
            var role = await _context.Role.FindAsync(id);

            if (role == null)
                return NotFound();

            role.Name = dto.Name;

            await _context.SaveChangesAsync();

            var result = new RoleDto
            { 
                Id = role.RoleId,
                Name = role.Name,
            };
            return Ok(result);

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteRole (int id)
        {
            if (id is >= 1 and <= 4)
                return Conflict("Built-in RepairNet roles cannot be deleted.");
            var role = await _context.Role.FindAsync (id);
            if(role == null)
                return NotFound();

            _context.Role.Remove(role);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
