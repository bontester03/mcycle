using CycleCare.Domain.Enums;

namespace CycleCare.Domain.Entities;

public class DailyLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CycleId { get; set; }

    public DateOnly Date { get; set; }
    public FlowIntensity FlowIntensity { get; set; } = FlowIntensity.None;

    public string? Mood { get; set; }

    /// <summary>Bit-flag combination of <see cref="Symptom"/> values.</summary>
    public Symptom Symptoms { get; set; } = Symptom.None;

    public string? Notes { get; set; }

    public Cycle Cycle { get; set; } = null!;
}
