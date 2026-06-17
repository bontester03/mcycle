using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;
using CycleCare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CycleCare.Infrastructure.Persistence;

/// <summary>Seeds one demo user with several months of realistic cycles and logs.</summary>
public static class DataSeeder
{
    public const string DemoEmail = "demo@cyclecare.app";
    public const string DemoPassword = "Demo1234!";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(u => u.Email == DemoEmail, ct))
            return;

        var user = new User
        {
            Name = "Demo User",
            Email = DemoEmail,
            PasswordHash = hasher.Hash(DemoPassword),
            AverageCycleLength = 28,
            AveragePeriodLength = 5,
            CreatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        // Six cycles with slight natural variation in length.
        int[] cycleGaps = { 28, 30, 27, 29, 28, 26 };
        var rng = new Random(42);

        // Build start dates working backwards from the current cycle.
        var starts = new List<DateOnly>();
        var cursor = today.AddDays(-5); // current cycle started ~5 days ago
        starts.Add(cursor);
        foreach (var gap in cycleGaps)
        {
            cursor = cursor.AddDays(-gap);
            starts.Add(cursor);
        }
        starts.Reverse();

        for (var i = 0; i < starts.Count; i++)
        {
            var start = starts[i];
            var isCurrent = i == starts.Count - 1;
            var periodLength = rng.Next(4, 7);
            DateOnly? end = isCurrent ? null : start.AddDays(periodLength - 1);

            var cycle = new Cycle
            {
                UserId = user.Id,
                StartDate = start,
                EndDate = end,
                Notes = isCurrent ? "Current cycle" : null
            };

            // Daily logs across the bleed days.
            var bleedDays = isCurrent
                ? Math.Min(periodLength, today.DayNumber - start.DayNumber + 1)
                : periodLength;

            for (var d = 0; d < bleedDays; d++)
            {
                var flow = d switch
                {
                    0 => FlowIntensity.Medium,
                    1 => FlowIntensity.Heavy,
                    2 => FlowIntensity.Medium,
                    _ => FlowIntensity.Light
                };

                cycle.DailyLogs.Add(new DailyLog
                {
                    CycleId = cycle.Id,
                    Date = start.AddDays(d),
                    FlowIntensity = flow,
                    Mood = d == 0 ? "Tired" : "Okay",
                    Symptoms = d <= 1 ? Symptom.Cramps | Symptom.Fatigue : Symptom.Bloating,
                    Notes = null
                });
            }

            user.Cycles.Add(cycle);
        }

        await db.Users.AddAsync(user, ct);
        await db.SaveChangesAsync(ct);
    }
}
