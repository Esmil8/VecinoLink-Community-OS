using CommunityManager.Application.DTOs.Member;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController(IMemberService memberService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberResponseDTO>>> GetAll()
        {
            var members = await memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberResponseDTO>> GetById(int id)
        {
            var member = await memberService.GetMemberByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpPost]
        public async Task<ActionResult<MemberCreateDTO>> Create([FromBody] MemberCreateDTO dto)
        {
            var result = await memberService.CreateMemberAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MemberUpdateDTO>> Update(int id, [FromBody] MemberUpdateDTO dto)
        {
            try
            {
                var result = await memberService.UpdateMemberAsync(id, dto);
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
            var success = await memberService.DeleteMemberAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
