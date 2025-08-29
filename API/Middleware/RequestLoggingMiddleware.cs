using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IO;

namespace API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestPath = context.Request.Path;
            var requestMethod = context.Request.Method;
            
            _logger.LogInformation("Starting request {Method} {Path}", requestMethod, requestPath);

            try
            {
                await _next(context);
                stopwatch.Stop();

                _logger.LogInformation(
                    "Request {Method} {Path} completed with status code {StatusCode} in {ElapsedMilliseconds}ms",
                    requestMethod,
                    requestPath,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds);
            }
            catch (Exception)
            {
                stopwatch.Stop();
                _logger.LogWarning(
                    "Request {Method} {Path} failed after {ElapsedMilliseconds}ms",
                    requestMethod,
                    requestPath,
                    stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }
}
