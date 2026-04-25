using CommunityManager.Application.DTOs.MemberPhone;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemberPhonesController(IMemberPhoneService memberPhoneService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberPhoneResponseDTO>>> GetAll()
        {
            var phones = await memberPhoneService.GetAllMemberPhonesAsync();
            return Ok(phones);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberPhoneResponseDTO>> GetById(int id)
        {
            var phone = await memberPhoneService.GetMemberPhoneByIdAsync(id);
            if (phone == null) return NotFound();
            return Ok(phone);
        }

        [HttpPost]
        public async Task<ActionResult<MemberPhoneCreateDTO>> Create([FromBody] MemberPhoneCreateDTO dto)
        {
            var result = await memberPhoneService.CreateMemberPhoneAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MemberPhoneUpdateDTO>> Update(int id, [FromBody] MemberPhoneUpdateDTO dto)
        {
            try
            {
                var result = await memberPhoneService.UpdateMemberPhoneAsync(id, dto);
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
            var success = await memberPhoneService.DeleteMemberPhoneAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
