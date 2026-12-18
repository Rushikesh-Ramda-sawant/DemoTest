using EFCoreDemo.Persistence.Entities;

namespace EFCoreDemo.Services.Interfaces;

public sealed record JwtTokenResult(string Token, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(User user);
}
