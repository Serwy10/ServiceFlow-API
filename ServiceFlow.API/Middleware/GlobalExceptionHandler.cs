using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
namespace ServiceFlow.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {

        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {

            var exceptionResult = exception switch 
            {
               SqlException ex=>ex,
                DbUpdateException
                {
                    InnerException:SqlException ex
                    
                }=>ex,

                _=>null
            };

            Result result;

            if(exceptionResult?.Number is 2601 or 2627)
            {
                httpContext.Response.StatusCode = 409;

                result = Result.Failure(
                    enErrorType.conflict,
                    "A record with the same unique value already exists.");
            }
            else
            {
                httpContext.Response.StatusCode = 500;
                _logger.LogError(exception,
                "Unexpected error. TraceId: {TraceId}",
                httpContext.TraceIdentifier);

                result = Result.Failure(
              enErrorType.internalServerError,
              "An unexpected error occurred.");
            }

            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);

            return true;
        }
    }
}
