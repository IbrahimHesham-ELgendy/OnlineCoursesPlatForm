using OnlineCoursesPlatForm.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace OnlineCoursesPlatForm.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
            catch (ValidationException ex)
            {
                await WriteAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    "Validation failed.",
                    new[] { ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access attempt.");

                await WriteAsync(
                    context,
                    HttpStatusCode.Unauthorized,
                    "You are not authorized to perform this action.",
                    null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");

                await WriteAsync(
                    context,
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred. Please try again later.",
                    null);
            }
        }

        private static Task WriteAsync(
            HttpContext context,
            HttpStatusCode statusCode,
            string message,
            IEnumerable<string>? errors)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = ApiResponse.FailureResponse(
                errors ?? new[] { message },
                message);

            var json = JsonSerializer.Serialize(
                response,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

            return context.Response.WriteAsync(json);
        }
    }

    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddleware(
            this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
