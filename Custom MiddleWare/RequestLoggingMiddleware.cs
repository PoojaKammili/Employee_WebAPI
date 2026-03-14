using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Employee_Management_API.Custom_MiddleWare
{
    public class RequestLoggingMiddleware
    {
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next,ILogger<RequestLoggingMiddleware> logger)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation(
                "Incoming Request: {method} {url}",
                context.Request.Method,
                context.Request.Path+context.Request.QueryString);

            await _next(context);  

            _logger.LogInformation(
                "Outgoing Response: {statuscode}",
                context.Response.StatusCode);
        }
    }
}