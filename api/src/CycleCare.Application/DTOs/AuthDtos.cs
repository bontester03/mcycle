namespace CycleCare.Application.DTOs;

public record RegisterRequest(
    string Name,
    string Email,
    string Password,
    int? AverageCycleLength,
    int? AveragePeriodLength);

public record LoginRequest(string Email, string Password);

public record RefreshRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt,
    UserDto User);

public record UserDto(
    Guid Id,
    string Name,
    string Email,
    int AverageCycleLength,
    int AveragePeriodLength,
    DateTime CreatedAt);
