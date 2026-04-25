using CommunityManager.Application.DTOs.Attendance;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendancesController(IAttendanceService attendanceService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceResponseDTO>>> GetAll()
        {
            var attendances = await attendanceService.GetAllAttendancesAsync();
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttendanceResponseDTO>> GetById(int id)
        {
            var attendance = await attendanceService.GetAttendanceByIdAsync(id);
            if (attendance == null) return NotFound();
            return Ok(attendance);
        }

        [HttpPost]
        public async Task<ActionResult<AttendanceCreateDTO>> Create([FromBody] AttendanceCreateDTO dto)
        {
            var result = await attendanceService.CreateAttendanceAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AttendanceUpdateDTO>> Update(int id, [FromBody] AttendanceUpdateDTO dto)
        {
            try
            {
                var result = await attendanceService.UpdateAttendanceAsync(id, dto);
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
            var success = await attendanceService.DeleteAttendanceAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
