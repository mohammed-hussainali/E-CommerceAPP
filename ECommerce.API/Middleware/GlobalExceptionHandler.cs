using ECommerce.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, message) = exception switch
            {
                ItemNotFoundEx =>
                    (StatusCodes.Status404NotFound, exception.Message),

                BusinessExceptions =>
                    (StatusCodes.Status400BadRequest, exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "An unexpected error occurred.")
            };

            if (statusCode >= 500)
                _logger.LogError(exception, "Unexpected error");
            else
                _logger.LogWarning(exception, "Request failed");

            context.Response.StatusCode = statusCode;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = message,
                Instance = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(
                problem,
                cancellationToken);

            return true;
        }
    }
}
