using System.Diagnostics;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Logs every HTTP request: method, path, status code, and elapsed time.
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            _logger.LogInformation(
                "[REQUEST]  {Method} {Path} — started at {Time}",
                context.Request.Method,
                context.Request.Path,
                DateTime.UtcNow.ToString("HH:mm:ss"));

            await _next(context);

            sw.Stop();

            _logger.LogInformation(
                "[RESPONSE] {Method} {Path} → {StatusCode} ({Elapsed}ms)",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                sw.ElapsedMilliseconds);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) =>
            app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
