using FastEndpoints;

namespace EFCoreDemo.Endpoints;

public sealed class RootEndpoint : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/");
        AllowAnonymous();
    }

    public override Task HandleAsync(CancellationToken ct) =>
        Send.StringAsync("Hello World!", cancellation: ct);
}
