using Microsoft.AspNetCore.Mvc;
using CommunityManager.Application.Interfaces;
using CommunityManager.Application.DTOs.WorkTask;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestUpdateController(IWorkTaskService service) : ControllerBase
    {
        [HttpPut("{id}")]
        public async Task<IActionResult> TestUpdate(int id)
        {
            try {
                var dto = new WorkTaskUpdateDTO { StatusId = 3 };
                await service.UpdateWorkTaskAsync(id, dto);
                return Ok("Update Success");
            } catch (Exception ex) {
                return Problem(ex.ToString());
            }
        }
    }
}
