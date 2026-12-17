using EFCoreDemo.Data;
using FastEndpoints;

namespace EFCoreDemo.Endpoints;

public sealed record DbCheckResponse(bool Connected);

public sealed class DbCheckEndpoint(AppDbContext db) : EndpointWithoutRequest<DbCheckResponse>
{
    public override void Configure()
    {
        Get("/db-check");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var canConnect = await db.Database.CanConnectAsync(ct);
        if (canConnect)
        {
            await Send.OkAsync(new DbCheckResponse(true), ct);
            return;
        }

        await Send.ResultAsync(
            Results.Problem("Cannot connect to SQL Server.", statusCode: StatusCodes.Status503ServiceUnavailable));
    }
}
