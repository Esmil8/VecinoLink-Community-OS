using CommunityManager.Application.DTOs.WorkTask;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkTasksController(IWorkTaskService workTaskService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkTaskResponseDTO>>> GetAll()
        {
            var tasks = await workTaskService.GetAllWorkTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkTaskResponseDTO>> GetById(int id)
        {
            var task = await workTaskService.GetWorkTaskByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        [Authorize(Roles = "Vecino,Directiva,Presidente")]
        public async Task<ActionResult<WorkTaskCreateDTO>> Create([FromBody] WorkTaskCreateDTO dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
            var result = await workTaskService.CreateWorkTaskAsync(dto, userId);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Directiva,Presidente")]
        public async Task<ActionResult<WorkTaskUpdateDTO>> Update(int id, [FromBody] WorkTaskUpdateDTO dto)
        {
            try
            {
                var result = await workTaskService.UpdateWorkTaskAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Directiva,Presidente")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await workTaskService.DeleteWorkTaskAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
