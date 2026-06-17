using CycleCare.Domain.Entities;

namespace CycleCare.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public record TokenResult(string Token, DateTime ExpiresAt);

public interface IJwtTokenService
{
    TokenResult CreateAccessToken(User user);

    /// <summary>Returns an opaque refresh token and its expiry.</summary>
    TokenResult CreateRefreshToken();

    /// <summary>Hash used to persist refresh tokens at rest.</summary>
    string HashRefreshToken(string refreshToken);
}

/// <summary>Resolves the authenticated user's id from the current request.</summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    Guid GetRequiredUserId();
}
