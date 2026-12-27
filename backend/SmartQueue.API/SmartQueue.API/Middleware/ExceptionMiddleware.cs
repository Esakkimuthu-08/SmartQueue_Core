using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SmartQueue.API.Exceptions;

namespace SmartQueue.API.Middleware
{
    public class ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex) when (
                !context.Response.HasStarted &&
                !context.RequestAborted.IsCancellationRequested)
            {
                var (statusCode, message) = ex switch
                {
                    AppException appEx when
                        appEx.StatusCode is >= 400 and < 500 =>
                        (appEx.StatusCode, appEx.Message),

                    DbUpdateException
                    {
                        InnerException: SqlException
                        { Number: 2601 or 2627 }
                    } => (409, "A record already exists"),

                    _ => (500, "Internal Server Error")
                };

                if (statusCode == 500)
                {
                    if (statusCode == 500)
                    {
                        logger.LogError(ex,
                            "Unhandled exception. TraceId: {TraceId}",
                            context.TraceIdentifier);
                    }
                }

                context.Response.Clear();
                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(new
                {
                    message,
                    traceId = context.TraceIdentifier
                });
            }
        }
    }
}