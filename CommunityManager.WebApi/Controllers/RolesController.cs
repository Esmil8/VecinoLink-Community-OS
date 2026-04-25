using CommunityManager.Application.DTOs.Role;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController(IRoleService roleService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleResponseDTO>>> GetAll()
        {
            var roles = await roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoleResponseDTO>> GetById(int id)
        {
            var role = await roleService.GetRoleByIdAsync(id);
            if (role == null) return NotFound();
            return Ok(role);
        }

        [HttpPost]
        public async Task<ActionResult<RoleCreateDTO>> Create([FromBody] RoleCreateDTO dto)
        {
            var result = await roleService.CreateRoleAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RoleUpdateDTO>> Update(int id, [FromBody] RoleUpdateDTO dto)
        {
            try
            {
                var result = await roleService.UpdateRoleAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await roleService.DeleteRoleAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
