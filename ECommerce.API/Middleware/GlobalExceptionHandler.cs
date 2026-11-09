using ECommerce.Application.Exceptions;
using ECommerce.Domain.Interfaces;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;        
using Microsoft.Data.SqlClient;        
using Microsoft.EntityFrameworkCore;   

namespace ECommerce.API.Middleware
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, IAppLogger<GlobalExceptionHandler> _logger) : IExceptionHandler
    {

        public async ValueTask<bool> TryHandleAsync( HttpContext context,Exception exception,CancellationToken cancellationToken)
        {



            var (statusCode, message) = exception switch
            {
                DbUpdateConcurrencyException =>
                   (StatusCodes.Status409Conflict,
                    "The record was modified or deleted by another operation. Please reload and try again."),

                DbUpdateException dbEx =>
                    HandleDbUpdateException(dbEx),

                ItemNotFoundEx =>
                    (StatusCodes.Status404NotFound, exception.Message),

                BusinessExceptions =>
                    (StatusCodes.Status400BadRequest, exception.Message),



                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "An unexpected error occurred.")
            };



            if (statusCode >= 500)
                _logger.LoginError(exception, "Unexpected error");
            else
                _logger.LoginWarning("Request failed");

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

            return await problemDetailsService.TryWriteAsync(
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


        private (int StatusCode, string Message) HandleDbUpdateException(DbUpdateException dbEx)
        {
            if (dbEx.InnerException is SqlException sqlEx)
            {
                return sqlEx.Number switch
                {
                    // 2601 أو 2627: تكرار قيمة فريدة
                    2601 or 2627 => (
                        StatusCodes.Status409Conflict,
                        "A record with the same unique value already exists."
                    ),
                    // 547: مشكلة في العلاقات (Foreign Key)
                    547 => (
                        StatusCodes.Status400BadRequest,
                        "The operation cannot be completed because related data depends on this record."
                    ),
                    // 515: محاولة إدخال NULL في حقل إجباري
                    515 => (
                        StatusCodes.Status400BadRequest,
                        "A required field is missing or cannot be null."
                    ),
                    // أي خطأ SQL آخر
                    _ => (
                        StatusCodes.Status500InternalServerError,
                        "A database operation failed. Please contact the administrator."
                    )
                };
            }
            return (
                StatusCodes.Status500InternalServerError,
                "An error occurred while updating the database."
            );
        }
    }



}
