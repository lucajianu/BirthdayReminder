using BirthdayReminder.Api.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayReminder.Api.Controllers;

/// <summary>
/// Development-only endpoints for manual testing. Remove before production.
/// </summary>
[ApiController]
[Route("api/debug")]
public class DebugController : ControllerBase
{
    private readonly BirthdayCheckJob _job;
    private readonly ILogger<DebugController> _logger;

    public DebugController(BirthdayCheckJob job, ILogger<DebugController> logger)
    {
        _job = job;
        _logger = logger;
    }

    /// <summary>
    /// Manually trigger the birthday check job right now.
    /// Useful for testing without waiting for the midnight cron schedule.
    /// </summary>
    [HttpPost("run-birthday-check")]
    public async Task<IActionResult> RunBirthdayCheck()
    {
        _logger.LogInformation("Birthday check manually triggered via debug endpoint");
        await _job.RunAsync();
        return Ok(new { message = "Birthday check completed. Check API logs for details." });
    }
}
