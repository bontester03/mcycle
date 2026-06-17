namespace CycleCare.Domain.Entities;

public class Cycle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }

    /// <summary>First day of the period / cycle.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Null while the cycle is still in progress.</summary>
    public DateOnly? EndDate { get; set; }

    public string? Notes { get; set; }

    public User User { get; set; } = null!;
    public ICollection<DailyLog> DailyLogs { get; set; } = new List<DailyLog>();
}
