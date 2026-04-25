using Microsoft.AspNetCore.Mvc;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckController(ApplicationDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCounts()
        {
            return Ok(new { 
                Statuses = await context.Statuses.CountAsync(), 
                Roles = await context.Roles.CountAsync(),
                ActivityTypes = await context.ActivityTypes.CountAsync()
            });
        }
    }
}
