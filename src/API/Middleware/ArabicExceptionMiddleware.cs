using RestaurantWasteSolution.Application.Common;
using System.Net;
using System.Text.Json;

namespace RestaurantWasteSolution.API.Middleware
{
    /// <summary>
    /// Middleware to handle exceptions and return Arabic error messages
    /// </summary>
    public class ArabicExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ArabicExceptionMiddleware> _logger;

        public ArabicExceptionMiddleware(RequestDelegate next, ILogger<ArabicExceptionMiddleware> logger)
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
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var (statusCode, message) = exception switch
            {
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, exception.Message),
                InvalidOperationException => (StatusCodes.Status400BadRequest, exception.Message),
                KeyNotFoundException => (StatusCodes.Status404NotFound, ErrorMessages.NotFound),
                ArgumentException => (StatusCodes.Status400BadRequest, ErrorMessages.BadRequest),
                _ => (StatusCodes.Status500InternalServerError, ErrorMessages.ServerError)
            };

            // If message is not already in Arabic (from our ErrorMessages), use generic Arabic message
            if (!IsArabicMessage(message))
            {
                message = statusCode switch
                {
                    StatusCodes.Status401Unauthorized => ErrorMessages.Unauthorized,
                    StatusCodes.Status404NotFound => ErrorMessages.NotFound,
                    StatusCodes.Status400BadRequest => ErrorMessages.BadRequest,
                    StatusCodes.Status500InternalServerError => ErrorMessages.ServerError,
                    _ => ErrorMessages.ServerError
                };
            }

            context.Response.StatusCode = statusCode;

            var response = new
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Timestamp = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return context.Response.WriteAsync(json);
        }

        private static bool IsArabicMessage(string message)
        {
            if (string.IsNullOrEmpty(message)) return false;
            // Check if message contains Arabic characters
            return message.Any(c => c >= 0x0600 && c <= 0x06FF);
        }
    }
}
