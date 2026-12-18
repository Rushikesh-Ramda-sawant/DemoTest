using FastEndpoints;

namespace EFCoreDemo.Api.Extensions;

public sealed class ApiErrorResponse
{
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public Dictionary<string, string[]>? Errors { get; init; }
}

public static class ExceptionMiddleware
{
    private const string UnexpectedErrorMessage =
        "An unexpected error occurred while processing your request.";

    public static void ConfigureExceptionHandler(this IApplicationBuilder app)
    {
        app.Use(async (context, next) =>
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // Client disconnected before the response finished.
            }
            catch (ValidationFailureException ex)
            {
                if (context.Response.HasStarted)
                    return;

                var statusCode = ex.StatusCode ?? StatusCodes.Status400BadRequest;
                var errors = ex.Failures?
                    .GroupBy(f => f.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(f => f.ErrorMessage).ToArray());

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(new ApiErrorResponse
                {
                    StatusCode = statusCode,
                    Message = ex.Message,
                    Errors = errors
                });
            }
            catch (Exception ex)
            {
                var logger = context.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("ExceptionMiddleware");
                logger.LogError(ex, "Unhandled exception while processing {Method} {Path}.",
                    context.Request.Method, context.Request.Path);

                if (context.Response.HasStarted)
                    return;

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(new ApiErrorResponse
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = UnexpectedErrorMessage
                });
            }
        });
    }
}
