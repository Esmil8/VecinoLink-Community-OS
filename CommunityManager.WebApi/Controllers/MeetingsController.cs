using CommunityManager.Application.DTOs.Meeting;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingsController(IMeetingService meetingService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeetingResponseDTO>>> GetAll()
        {
            var meetings = await meetingService.GetAllMeetingsAsync();
            return Ok(meetings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingResponseDTO>> GetById(int id)
        {
            var meeting = await meetingService.GetMeetingByIdAsync(id);
            if (meeting == null) return NotFound();
            return Ok(meeting);
        }

        [HttpPost]
        [Authorize(Roles = "Directiva")]
        public async Task<ActionResult<MeetingCreateDTO>> Create([FromBody] MeetingCreateDTO dto)
        {
            var result = await meetingService.CreateMeetingAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Directiva")]
        public async Task<ActionResult<MeetingUpdateDTO>> Update(int id, [FromBody] MeetingUpdateDTO dto)
        {
            try
            {
                var result = await meetingService.UpdateMeetingAsync(id, dto);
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
            var success = await meetingService.DeleteMeetingAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}/attendees")]
        public async Task<ActionResult<IEnumerable<AttendeeResponseDTO>>> GetAttendees(int id)
        {
            var result = await meetingService.GetAttendeesAsync(id);
            return Ok(result);
        }
    }
}
