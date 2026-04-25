using Microsoft.AspNetCore.Mvc;
using CommunityManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CommunityManager.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DumpController(ApplicationDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Dump()
        {
            var s = await context.Statuses.Select(x => new { x.StatusId, x.Name }).ToListAsync();
            var at = await context.ActivityTypes.Select(x => new { x.ActivityTypeId, x.Name }).ToListAsync();
            return Ok(new { Statuses = s, ActivityTypes = at });
        }
    }
}
