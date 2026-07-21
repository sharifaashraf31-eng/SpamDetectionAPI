using SpamDetectionAPI.Services;
using SpamDetectionAPI.Models;

namespace SpamDetectionAPI.Middleware
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, LoggingService logger)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await logger.CreateLogAsync(new SystemLog
                {
                    Email = "ERROR",
                    IpAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    SpamScore = 0,
                    Classification = "Exception",
                    Decision = ex.Message,
                    Endpoint = context.Request.Path,
                    Timestamp = DateTime.UtcNow
                });

                throw;
            }
        }
    }
}