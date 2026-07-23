using System.Net;
using System.Text.Json;

namespace SmartDairy.Middleware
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


        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                await HandleExceptionAsync(context, ex);
            }
        }


        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;


            var response = new
            {
                Success = false,
                StatusCode = context.Response.StatusCode,
                Message = "Something went wrong. Please try again later.",
                Error = exception.Message,
                Time = DateTime.UtcNow
            };


            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json);
        }
    }
}