using Microsoft.AspNetCore.Mvc;
using SpamDetectionAPI.Services;

namespace SpamDetectionAPI.Controllers
{
    [ApiController]
    [Route("api/admin/logs")]
    public class LogController : ControllerBase
    {
        private readonly LoggingService _logger;

        public LogController(LoggingService logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _logger.GetAllLogsAsync();
            return Ok(logs);
        }
    }
}
