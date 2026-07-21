using Microsoft.AspNetCore.Mvc;
using SpamDetectionAPI.Services;

namespace SpamDetectionAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly RegistrationService _service;

        public AdminController(RegistrationService service)
        {
            _service = service;
        }

        // ================= ALL USERS =================
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        // ================= TOTAL COUNT =================
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var data = await _service.GetAllAsync();
            return Ok(new
            {
                totalRegistrations = data.Count
            });
        }

        // ================= BY IP =================
        [HttpGet("ip/{ip}")]
        public async Task<IActionResult> GetByIp(string ip)
        {
            var data = await _service.GetAllAsync();
            var result = data.Where(x => x.IpAddress == ip).ToList();

            return Ok(result);
        }

        // ================= STATS =================
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var data = await _service.GetAllAsync();

            var total = data.Count;

            var genuine = data.Count(x => x.Classification == "Genuine");

            var suspicious = data.Count(x => x.Classification == "Suspicious");

            var spam = data.Count(x => x.Classification == "Spam");

            return Ok(new
            {
                totalRegistrations = total,
                genuineRegistrations = genuine,
                suspiciousRegistrations = suspicious,
                spamRegistrations = spam
            });
        }
    }
}