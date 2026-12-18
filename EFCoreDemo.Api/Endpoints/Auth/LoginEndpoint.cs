using EFCoreDemo.Api.Endpoints.Users;
using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Api.Endpoints.Auth;

public sealed record LoginRequest
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public sealed record LoginResponse(
    string Token,
    DateTime ExpiresAtUtc,
    UserResponse User);

public sealed class LoginEndpoint(
    IDataService<User> users,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenService jwtTokenService) : Endpoint<LoginRequest, LoginResponse>
{
    public override void Configure()
    {
        Post("/auth/login");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Authenticates a user and returns a JWT token.")
            .WithDescription("Verifies email and password and issues a signed JWT Bearer token.")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .AutoTagOverride("Auth"));
    }

    public override async Task HandleAsync(LoginRequest request, CancellationToken ct)
    {
        if (request is null)
            ThrowError("A login payload is required.", StatusCodes.Status400BadRequest);

        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var password = request.Password ?? string.Empty;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            ThrowError("Email and password are required.", StatusCodes.Status400BadRequest);

        var user = await users.Query(x => x.Email == email)
            .FirstOrDefaultAsync(ct);

        if (user is null)
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            await users.Update(user, ct);
        }

        var tokenResult = jwtTokenService.CreateToken(user);
        await Send.OkAsync(
            new LoginResponse(tokenResult.Token, tokenResult.ExpiresAtUtc, UserResponse.From(user)),
            ct);
    }
}
