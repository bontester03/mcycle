namespace CycleCare.Domain.Enums;

/// <summary>
/// Symptoms are stored as a bit-flag combination so a single daily log
/// can record several symptoms at once.
/// </summary>
[Flags]
public enum Symptom
{
    None = 0,
    Cramps = 1 << 0,
    Headache = 1 << 1,
    Bloating = 1 << 2,
    Fatigue = 1 << 3,
    Acne = 1 << 4,
    BackPain = 1 << 5,
    Nausea = 1 << 6,
    TenderBreasts = 1 << 7,
    Cravings = 1 << 8,
    MoodSwings = 1 << 9
}
