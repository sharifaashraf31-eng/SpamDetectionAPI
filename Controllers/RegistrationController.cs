using Microsoft.AspNetCore.Mvc;
using SpamDetectionAPI.Models;
using SpamDetectionAPI.Services;
using System.Security.Cryptography;
using System.Text;

namespace SpamDetectionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly RegistrationService _service;
        private readonly SpamScoringService _scoring;
        private readonly ValidationService _validation;
        private readonly LoggingService _logger;
        private readonly VpnDetectionService _vpnService;

        // 👇 THIS IS CONSTRUCTOR INJECTION (PUT HERE)
        public RegistrationController(
            RegistrationService service,
            SpamScoringService scoring,
            ValidationService validation,
            LoggingService logger,
            VpnDetectionService vpnService
         )
        {
            _service = service;
            _scoring = scoring;
            _validation = validation;
            _logger = logger;
            _vpnService = vpnService;
        }
        private string GenerateDeviceId(string ip, string userAgent)
        {
            var raw = ip + userAgent;
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserRegistration user)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrEmpty(ip) || ip == "::1")
            {
                ip = "127.0.0.1";
            }

            user.IpAddress = ip;
            user.UserAgent = Request.Headers["User-Agent"].ToString();
            user.DeviceId = GenerateDeviceId(user.IpAddress, user.UserAgent);
            var previousRegistrations = await _service.CountRecentRegistrationsByIpAsync(user.IpAddress, 10);

            var result = _scoring.CalculateScore(user);
            user.AiConfidence = (int)result.AiConfidence;
            user.ConfidenceScore = result.ConfidenceScore;
            user.SpamScore = result.SpamScore;
            user.Classification = result.Classification;
            user.Recommendation = result.Recommendation;
            user.Reasons = result.Reasons;
            bool isVpn = await _vpnService.IsVpnOrProxyAsync(user.IpAddress);
            if (isVpn)
            {
                result.SpamScore += 25;
                result.Reasons.Add("VPN/Proxy detected");
            }

  
            var similarEmails = await _service.CountSimilarEmailPrefixAsync(user.Email);

            if (similarEmails >= 3)
            {
                result.SpamScore += 15;
                result.Reasons.Add("Similar email prefixes detected");

                // Recalculate classification
                if (result.SpamScore <= 20)
                    result.Classification = "Genuine";
                else if (result.SpamScore <= 60)
                    result.Classification = "Suspicious";
                else
                    result.Classification = "Spam";
            }
            var similarNames = await _service.CountSimilarNamesAsync(user.Name);

            if (similarNames >= 3)
            {
                result.SpamScore += 15;
                result.Reasons.Add("Similar names detected");

                if (result.SpamScore <= 20)
                    result.Classification = "Genuine";
                else if (result.SpamScore <= 60)
                    result.Classification = "Suspicious";
                else
                    result.Classification = "Spam";
            }

            if (previousRegistrations >= 3)
            {
                result.SpamScore += 25;
                result.Reasons.Add("More than 3 registrations from the same IP within 10 minutes");

                // Recalculate classification
                if (result.SpamScore >= 60)
                {
                    result.Classification = "Spam";
                    result.Recommendation = "Reject";
                }
                else if (result.SpamScore >= 20)
                {
                    result.Classification = "Suspicious";
                    result.Recommendation = "Manual Review";
                }
                else
                {
                    result.Classification = "Genuine";
                    result.Recommendation = "Approve";
                }
            }
            user.AiConfidence = (int)result.AiConfidence;
            user.ConfidenceScore = result.ConfidenceScore;
            user.SpamScore = result.SpamScore;
            user.Classification = result.Classification;
            user.Recommendation = result.Recommendation;
            user.Reasons = result.Reasons;


            await _service.CreateAsync(user);
            await _logger.CreateLogAsync(new SystemLog
            {
                Email = user.Email,
                IpAddress = user.IpAddress,
                SpamScore = result.SpamScore,
                Classification = result.Classification,
                Decision = result.Recommendation,
                Endpoint = "/api/registration"
            });

            return Ok(new
            {
                message = "User registered",
                ipAddress = user.IpAddress,
                spamScore = result.SpamScore,
                spamProbability = result.SpamProbability,
                classification = result.Classification,
                confidenceScore = result.ConfidenceScore,
                recommendation = result.Recommendation,
                reasons = result.Reasons
        });
        }
    }  
}

