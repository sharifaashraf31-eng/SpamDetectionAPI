using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IMongoCollection<UserRegistration> _users;

        public AdminDashboardController(IMongoDatabase db)
        {
            _users = db.GetCollection<UserRegistration>("Registrations");
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var users = await _users.Find(_ => true).ToListAsync();

            // ================= SUMMARY =================
            var summary = new
            {
                totalRegistrations = users.Count,
                spamCount = users.Count(x => x.Classification == "Spam"),
                suspiciousCount = users.Count(x => x.Classification == "Suspicious"),
                genuineCount = users.Count(x => x.Classification == "Genuine"),
                averageRiskScore = users.Count == 0 ? 0 : users.Average(x => x.SpamScore)
            };

            // ================= INSIGHTS =================
            var insights = users.Select(x => new
            {
                email = x.Email,
                name = x.Name,

                ipAddress = x.IpAddress,
                deviceId = x.DeviceId,
                userAgent = x.UserAgent,

                riskScore = x.SpamScore,
               

                classification = x.Classification,
                recommendation = x.Recommendation,

                spamReasons = x.Reasons,
                AiConfidence = x.AiConfidence,
                ConfidenceScore = x.ConfidenceScore,


                // ================= HISTORY =================

                registrationHistoryCount = users.Count(u => u.Email == x.Email),

                previousAccountsFromSameIp = users.Count(u => u.IpAddress == x.IpAddress)
            })
            .OrderByDescending(x => x.riskScore)
            .ToList();

            // ================= HIGH RISK IPS =================
            var highRiskIps = users
                .GroupBy(x => x.IpAddress)
                .Where(g => g.Count() >= 3)
                .Select(g => new
                {
                    ip = g.Key,
                    total = g.Count(),
                    spamCount = g.Count(x => x.Classification == "Spam")
                })
                .OrderByDescending(x => x.total)
                .ToList();

            // ================= RESPONSE =================
            return Ok(new
            {
                summary,
                insights,
                highRiskIps,
                registrations = users
            });
        }
    }
}