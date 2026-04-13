using Microsoft.AspNetCore.Mvc;
using SmartExpenseTracker.Domain.Common;

namespace SmartExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly ILogger<HealthCheckController> _logger;

    public HealthCheckController(ILogger<HealthCheckController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetHealth()
    {
        _logger.LogInformation("Health check endpoint called");
        return Ok(ApiResponse<object>.Ok(new { status = "healthy" }, "API is running successfully"));
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "Pong! API is alive", timestamp = DateTime.UtcNow });
    }
}
