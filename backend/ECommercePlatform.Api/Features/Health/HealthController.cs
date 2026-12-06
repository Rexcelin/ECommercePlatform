
using ECommercePlatform.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Health;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _context;

    public HealthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var connected =
            await _context.Database.CanConnectAsync();

        if (!connected)
        {
            return StatusCode(503, new
            {
                Status = "Unavailable",
                Database = "Not Connected"
            });
        }

        return Ok(new
        {
            Status = "Running",
            Database = "Connected"
        });
    }
}
