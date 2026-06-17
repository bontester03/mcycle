using CycleCare.Application.DTOs;
using CycleCare.Domain.Entities;
using CycleCare.Domain.Enums;

namespace CycleCare.Application.Common;

public static class Mapping
{
    public static UserDto ToDto(this User u) =>
        new(u.Id, u.Name, u.Email, u.AverageCycleLength, u.AveragePeriodLength, u.CreatedAt);

    public static DailyLogDto ToDto(this DailyLog l) =>
        new(l.Id, l.CycleId, l.Date, l.FlowIntensity, l.Mood, SplitSymptoms(l.Symptoms), l.Notes);

    public static CycleDto ToDto(this Cycle c)
    {
        int? length = c.EndDate is { } end
            ? end.DayNumber - c.StartDate.DayNumber + 1
            : null;

        var logs = c.DailyLogs
            .OrderBy(l => l.Date)
            .Select(ToDto)
            .ToList();

        return new CycleDto(c.Id, c.StartDate, c.EndDate, c.Notes, length, logs);
    }

    public static Symptom CombineSymptoms(IEnumerable<Symptom>? symptoms)
    {
        if (symptoms is null) return Symptom.None;
        var result = Symptom.None;
        foreach (var s in symptoms) result |= s;
        return result;
    }

    public static IReadOnlyList<Symptom> SplitSymptoms(Symptom flags) =>
        Enum.GetValues<Symptom>()
            .Where(s => s != Symptom.None && flags.HasFlag(s))
            .ToList();
}
