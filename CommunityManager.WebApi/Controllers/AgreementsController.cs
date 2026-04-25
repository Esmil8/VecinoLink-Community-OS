using CommunityManager.Application.DTOs.Agreement;
using CommunityManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgreementsController(IAgreementService agreementService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgreementResponseDTO>>> GetAll()
        {
            var agreements = await agreementService.GetAllAgreementsAsync();
            return Ok(agreements);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AgreementResponseDTO>> GetById(int id)
        {
            var agreement = await agreementService.GetAgreementByIdAsync(id);
            if (agreement == null) return NotFound();
            return Ok(agreement);
        }

        [HttpPost]
        public async Task<ActionResult<AgreementCreateDTO>> Create([FromBody] AgreementCreateDTO dto)
        {
            var result = await agreementService.CreateAgreementAsync(dto);
            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AgreementUpdateDTO>> Update(int id, [FromBody] AgreementUpdateDTO dto)
        {
            try
            {
                var result = await agreementService.UpdateAgreementAsync(id, dto);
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
            var success = await agreementService.DeleteAgreementAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
