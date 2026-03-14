using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

namespace Employee_Management_API.Custom_MiddleWare
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;
        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger) { _next = next; _logger = logger; }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (!context.Response.HasStarted)
                {
                    await HandleStatusCode(context);
                }
            
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Unhandled exception occurred while processing {method} {url}",
                    context.Request.Method, context.Request.Path + context.Request.QueryString);

                await HandleExceptionAsync(context, ex);
            }
        }
        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var errorDetails = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = "Internal Server Error",
                    Detailed = ex.Message
                };

                await context.Response.WriteAsJsonAsync(errorDetails);
            }
        }
        private async Task HandleStatusCode(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            var statusCode = context.Response.StatusCode;

            if (statusCode == (int)HttpStatusCode.BadRequest ||
                statusCode == (int)HttpStatusCode.Unauthorized ||
                statusCode == (int)HttpStatusCode.Forbidden ||
                statusCode == (int)HttpStatusCode.NotFound)
            {
                var response = new
                {
                    StatusCode = statusCode,
                    Message = statusCode switch
                    {
                        400 => "Bad Request",
                        401 => "Unauthorized",
                        403 => "Forbidden",
                        404 => "Resource Not Found",
                        _ => "Request Error"
                    }
                };

                await context.Response.WriteAsJsonAsync(response);
            }

        }
    }
}
