using ECommerce.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Middleware
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetails,ILogger<GlobalExceptionHandler> _logger) : IExceptionHandler
    {
        

       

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

            //var problem = new ProblemDetails
            //{
            //    Status = statusCode,
            //    Title = message,
            //    Instance = context.Request.Path
            //};

            //await context.Response.WriteAsJsonAsync(
            //    problem,
            //    cancellationToken);

            //return true;

            return await problemDetails.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = context,
                    Exception = exception,
                    ProblemDetails = new ProblemDetails
                    {
                        Type=exception.GetType().Name,
                        Status = statusCode,
                        Title = message,
                        Instance = context.Request.Path,
                        Detail = statusCode >= 500 ? null : exception.Message

                    }
                }


            );
        }
    }
}
