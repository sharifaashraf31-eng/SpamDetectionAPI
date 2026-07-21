using System.Diagnostics;
using SpamDetectionAPI.Services;
using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, LoggingService logger)
        {
            var stopwatch = Stopwatch.StartNew();

            var request = context.Request;
            var ip = context.Connection.RemoteIpAddress?.ToString();

            await _next(context);

            stopwatch.Stop();

            var log = new SystemLog
            {
                Email = "N/A",
                IpAddress = ip ?? "unknown",
                SpamScore = 0,
                Classification = "RequestLog",
                Decision = context.Response.StatusCode.ToString(),
                Endpoint = request.Path,
                Timestamp = DateTime.UtcNow
            };

            await logger.CreateLogAsync(log);
        }
    }
}