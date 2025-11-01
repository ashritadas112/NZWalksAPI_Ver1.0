using System.Net;
using System.Text.Json;

namespace NZWalksAPI_Ver1._0.Middleware
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlerMiddleware> _logger;

        public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception caught by middleware");

                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";

                var errorId = Guid.NewGuid().ToString();

                var error = new
                {
                    Id = errorId,
                    Message = "Something went wrong. Please contact support with this id.",
                    Details = ex.Message
                };

                var json = JsonSerializer.Serialize(error);
                await httpContext.Response.WriteAsync(json);
            }
        }
    }
}
