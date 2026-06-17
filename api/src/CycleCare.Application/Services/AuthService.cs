using CycleCare.Application.Common;
using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;

namespace CycleCare.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;

    public AuthService(IUserRepository users, IUnitOfWork uow, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _users = users;
        _uow = uow;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email, ct))
            throw new ConflictException("An account with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            AverageCycleLength = request.AverageCycleLength ?? 28,
            AveragePeriodLength = request.AveragePeriodLength ?? 5
        };

        await _users.AddAsync(user, ct);
        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default)
    {
        var hash = _jwt.HashRefreshToken(request.RefreshToken);
        var user = await _users.GetByRefreshTokenHashAsync(hash, ct);

        if (user is null || user.RefreshTokenExpiresAt is null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedException("Invalid or expired refresh token.");

        return await IssueTokensAsync(user, ct);
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken ct)
    {
        var access = _jwt.CreateAccessToken(user);
        var refresh = _jwt.CreateRefreshToken();

        // Rotate the refresh token on every issue and store only its hash at rest.
        user.RefreshTokenHash = _jwt.HashRefreshToken(refresh.Token);
        user.RefreshTokenExpiresAt = refresh.ExpiresAt;

        await _uow.SaveChangesAsync(ct);

        return new AuthResponse(access.Token, refresh.Token, access.ExpiresAt, user.ToDto());
    }
}
