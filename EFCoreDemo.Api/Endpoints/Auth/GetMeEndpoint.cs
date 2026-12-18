using System.Security.Claims;
using EFCoreDemo.Api.Endpoints.Users;
using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Api.Endpoints.Auth;

public sealed class GetMeEndpoint(
    IDataService<User> users) : EndpointWithoutRequest<UserResponse>
{
    public override void Configure()
    {
        Get("/auth/me");
        Description(b => b
            .WithSummary("Gets the currently authenticated user.")
            .WithDescription("Reads the UserId claim from the JWT Bearer token and returns the user profile.")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound)
            .AutoTagOverride("Auth"));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdClaim = User.FindFirstValue("UserId");
        if (!int.TryParse(userIdClaim, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var user = await users.Query(x => x.Id == userId)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);

        if (user is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(UserResponse.From(user), ct);
    }
}
