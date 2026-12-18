using System.Net.Mail;
using EFCoreDemo.Persistence.Entities;
using EFCoreDemo.Services.Interfaces;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Api.Endpoints.Users;

public sealed record CreateUserRequest
{
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public sealed record UserResponse(
    int Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAtUtc)
{
    public static UserResponse From(User user) =>
        new(user.Id, user.FullName, user.Email, user.Role, user.CreatedAtUtc);
}

public sealed class CreateUserEndpoint(
    IDataService<User> users,
    IPasswordHasher<User> passwordHasher) : Endpoint<CreateUserRequest, UserResponse>
{
    public override void Configure()
    {
        Post("/users");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Registers a new user.")
            .WithDescription("Validates user details, hashes the password, and saves the user to SQL Server.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict)
            .AutoTagOverride("Users"));
    }

    public override async Task HandleAsync(CreateUserRequest request, CancellationToken ct)
    {
        if (request is null)
            ThrowError("A user request payload is required.", StatusCodes.Status400BadRequest);

        var fullName = request.FullName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
            ThrowError("Full name is required and must not exceed 100 characters.", StatusCodes.Status400BadRequest);

        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(email) || email.Length > 256 || !IsValidEmail(email))
            ThrowError("A valid email address (max 256 characters) is required.", StatusCodes.Status400BadRequest);

        var password = request.Password ?? string.Empty;
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 128)
            ThrowError("Password must be between 8 and 128 characters.", StatusCodes.Status400BadRequest);

        var emailExists = await users.Query(x => x.Email == email)
            .AnyAsync(ct);

        if (emailExists)
            ThrowError("A user with this email already exists.", StatusCodes.Status409Conflict);

        var user = new User
        {
            FullName = fullName,
            Email = email,
            Role = "User"
        };
        user.PasswordHash = passwordHasher.HashPassword(user, password);

        await users.Add(user, ct);

        Response = UserResponse.From(user);
        await Send.ResponseAsync(Response, StatusCodes.Status201Created, ct);
    }

    private static bool IsValidEmail(string email) =>
        MailAddress.TryCreate(email, out var address) &&
        string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
}
