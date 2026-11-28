using AstroBase.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AstroBase.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HealthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("database")]
    public async Task<IActionResult> CheckDatabase()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();

            if (!canConnect)
            {
                return StatusCode(503, new
                {
                    status = "Error",
                    database = "Disconnected"
                });
            }

            return Ok(new
            {
                status = "Success",
                database = "Connected",
                provider = "Supabase PostgreSQL"
            });
        }
        catch (Exception)
        {
            return StatusCode(503, new
            {
                status = "Error",
                message = "Database connection failed."
            });
        }
    }
}