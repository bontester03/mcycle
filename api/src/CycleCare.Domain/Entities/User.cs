namespace CycleCare.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Fallback average used for predictions before enough cycles are logged.</summary>
    public int AverageCycleLength { get; set; } = 28;

    /// <summary>Fallback average period (bleed) length in days.</summary>
    public int AveragePeriodLength { get; set; } = 5;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Refresh-token state (single active refresh token per user for simplicity).
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }

    public ICollection<Cycle> Cycles { get; set; } = new List<Cycle>();
}
