using System.Net;
using System.Text.Json;

namespace AiTaskPlatform.Api.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kritikus hiba történt a kérés feldolgozása közben.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = exception switch
            {
                ArgumentException => HttpStatusCode.BadRequest, 
                KeyNotFoundException => HttpStatusCode.NotFound, 
                UnauthorizedAccessException => HttpStatusCode.Unauthorized, 
                _ => HttpStatusCode.InternalServerError 
            };

            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = exception.Message,
                Detail = "Hiba történt a szerveren."
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}