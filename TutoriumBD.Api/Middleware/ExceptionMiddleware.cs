using System.Net;
using System.Text.Json;
using TutoriumBD.Core.Wrappers;
using TutoriumBD.Core.Exceptions; // <-- your DomainException namespace

namespace TutoriumBD.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
                _logger.LogError(ex, "⚠ Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            int statusCode;

            // Handle custom domain exceptions
            if (ex is DomainException domainEx)
            {
                statusCode = domainEx.StatusCode; // e.g., 409 for ConflictException
            }
            else
            {
                // Map other common exceptions
                statusCode = ex switch
                {
                    ArgumentException => (int)HttpStatusCode.BadRequest,
                    UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
                    _ => (int)HttpStatusCode.InternalServerError
                };
            }

            var response = ApiResponse.Error(
                message: ex.Message,
                data: null
            );

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var json = JsonSerializer.Serialize(response);

            return context.Response.WriteAsync(json);
        }
    }
}
