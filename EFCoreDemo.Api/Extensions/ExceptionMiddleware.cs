using EFCoreDemo.Services.Exceptions;
using FastEndpoints;
using Microsoft.AspNetCore.Diagnostics;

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
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            SuppressDiagnosticsCallback = ctx =>
                ctx.Exception is NotFoundException or ValidationFailureException,
            ExceptionHandler = async context =>
            {
                var feature = context.Features.Get<IExceptionHandlerFeature>();
                if (feature is null || context.Response.HasStarted)
                    return;

                var exception = feature.Error;
                var statusCode = ResolveStatusCode(exception);

                Dictionary<string, string[]>? errors = null;
                if (statusCode != StatusCodes.Status500InternalServerError &&
                    exception is ValidationFailureException validation &&
                    validation.Failures is not null)
                {
                    errors = validation.Failures
                        .GroupBy(f => f.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(f => f.ErrorMessage).ToArray());
                }

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(new ApiErrorResponse
                {
                    StatusCode = statusCode,
                    Message = statusCode == StatusCodes.Status500InternalServerError
                        ? UnexpectedErrorMessage
                        : exception.Message,
                    Errors = errors
                });
            }
        });
    }

    private static int ResolveStatusCode(Exception exception) => exception switch
    {
        ValidationFailureException validation => validation.StatusCode ?? StatusCodes.Status400BadRequest,
        NotFoundException => StatusCodes.Status404NotFound,
        _ => StatusCodes.Status500InternalServerError
    };
}
