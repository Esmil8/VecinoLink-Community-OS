using CommunityManager.Application.DTOs.Status;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusesController(IStatusService statusService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatusResponseDTO>>> GetAll()
        {
            var statuses = await statusService.GetAllStatusesAsync();
            return Ok(statuses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StatusResponseDTO>> GetById(int id)
        {
            var status = await statusService.GetStatusByIdAsync(id);
            if (status == null) return NotFound();
            return Ok(status);
        }

        [HttpPost]
        public async Task<ActionResult<StatusCreateDTO>> Create([FromBody] StatusCreateDTO dto)
        {
            var result = await statusService.CreateStatusAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StatusUpdateDTO>> Update(int id, [FromBody] StatusUpdateDTO dto)
        {
            try
            {
                var result = await statusService.UpdateStatusAsync(id, dto);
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
            var success = await statusService.DeleteStatusAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
