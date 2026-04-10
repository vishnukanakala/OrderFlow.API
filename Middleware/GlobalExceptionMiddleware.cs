using OrderFlow.API.Models;
using System.Net;
using System.Text.Json;

namespace OrderFlow.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IHostEnvironment env)
        {
            _next   = next;
            _logger = logger;
            _env    = env;
        }

        // This runs on every HTTP request
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass request to the next middleware/controller
                await _next(context);
            }
            catch (Exception ex)
            {
                // If anything throws, we catch it here
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse();

            switch (ex)
            {
                case KeyNotFoundException:
                    // Record not found
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.Message    = ex.Message;
                    break;

                case ArgumentException:
                    // Bad input
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Message    = ex.Message;
                    break;

                default:
                    // Any other unexpected error → 500
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.Message    = "An unexpected error occurred";
                    break;
            }

            // Show full error details only in Development (never expose in Production)
            if (_env.IsDevelopment())
                response.Details = ex.StackTrace;

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
