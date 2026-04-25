using CommunityManager.Application.DTOs.ActivityType;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityTypesController(IActivityTypeService activityTypeService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityTypeResponseDTO>>> GetAll()
        {
            var activityTypes = await activityTypeService.GetAllActivityTypesAsync();
            return Ok(activityTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityTypeResponseDTO>> GetById(int id)
        {
            var activityType = await activityTypeService.GetActivityTypeByIdAsync(id);
            if (activityType == null) return NotFound();
            return Ok(activityType);
        }

        [HttpPost]
        public async Task<ActionResult<ActivityTypeCreateDTO>> Create([FromBody] ActivityTypeCreateDTO dto)
        {
            var result = await activityTypeService.CreateActivityTypeAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ActivityTypeUpdateDTO>> Update(int id, [FromBody] ActivityTypeUpdateDTO dto)
        {
            try
            {
                var result = await activityTypeService.UpdateActivityTypeAsync(id, dto);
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
            var success = await activityTypeService.DeleteActivityTypeAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
