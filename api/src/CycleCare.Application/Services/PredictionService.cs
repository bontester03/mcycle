using CycleCare.Application.DTOs;
using CycleCare.Application.Interfaces;
using CycleCare.Domain.Entities;

namespace CycleCare.Application.Services;

/// <summary>
/// Calculates cycle predictions from a rolling average of logged cycles.
///
/// Evidence base:
///  • Fertile window — Wilcox, Weinberg &amp; Baird (1995) NEJM 333:1517-21 and
///    Wilcox et al. (2000) BMJ 321:1259: conception only occurs in a SIX-DAY window
///    that ENDS on the day of ovulation (5 days before + ovulation day); peak
///    probability (~0.33) is on ovulation day itself.
///  • Ovulation timing — Bull et al. (2019) npj Digital Medicine 2:83 (612,613
///    ovulatory cycles): mean luteal phase ≈ 12.4 days (not the textbook 14) and is
///    the *stable* part of the cycle, slightly longer for longer cycles. The
///    follicular phase carries most of the variability.
///  • Next-period uncertainty is expressed as ±1 SD of the user's own cycle lengths.
///
/// All maths is calendar-based (DateOnly.DayNumber) so it is timezone-safe.
/// Predictions are estimates only and not medical advice.
/// </summary>
public class PredictionService : IPredictionService
{
    public const string MethodText =
        "Ovulation estimated using a cycle-length–adjusted luteal phase (Bull et al., 2019); " +
        "fertile window is the 6 days ending on ovulation day (Wilcox et al., 1995/2000). " +
        "The next-period range is ±1 standard deviation of your logged cycle lengths.";

    public const string DisclaimerText =
        "Predictions are estimates based on your logged history and are not medical advice. " +
        "Cycles vary naturally — do not rely on this for contraception or diagnosis.";

    /// <summary>Number of most-recent cycle gaps used for the rolling average.</summary>
    private const int RollingWindow = 6;

    /// <summary>Fertile window length: 5 pre-ovulation days + ovulation day (Wilcox).</summary>
    private const int FertileWindowDays = 6;

    private readonly ICycleRepository _cycles;
    private readonly IUserRepository _users;
    private readonly ICurrentUserService _currentUser;

    public PredictionService(ICycleRepository cycles, IUserRepository users, ICurrentUserService currentUser)
    {
        _cycles = cycles;
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<PredictionDto> GetPredictionAsync(CancellationToken ct = default)
    {
        var userId = _currentUser.GetRequiredUserId();
        var user = await _users.GetByIdAsync(userId, ct)
            ?? throw new Common.NotFoundException("User not found.");
        var cycles = await _cycles.GetForUserAsync(userId, ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return Calculate(user, cycles, today);
    }

    /// <summary>
    /// Estimates the luteal phase (days from ovulation to next period) for a given
    /// cycle length. Linear fit anchored on Bull et al. (2019) reported means
    /// (≈12.4 d at a ~28–29 d cycle, ≈12.9 d at ~33 d), clamped to a physiological range.
    /// </summary>
    public static int EstimateLutealPhase(int cycleLength)
    {
        var luteal = 12.4 + 0.11 * (cycleLength - 28.5);
        luteal = Math.Clamp(luteal, 11, 16);
        return (int)Math.Round(luteal, MidpointRounding.AwayFromZero);
    }

    /// <summary>Pure calculation, exposed for unit testing.</summary>
    public static PredictionDto Calculate(User user, IReadOnlyList<Cycle> cycles, DateOnly today)
    {
        var starts = cycles
            .Select(c => c.StartDate)
            .OrderBy(d => d)
            .ToList();

        // Gaps between consecutive period starts = observed cycle lengths.
        var gaps = new List<int>();
        for (var i = 1; i < starts.Count; i++)
            gaps.Add(starts[i].DayNumber - starts[i - 1].DayNumber);

        var usedGaps = gaps.TakeLast(RollingWindow).ToList();
        var averageCycleLength = usedGaps.Count > 0
            ? (int)Math.Round(usedGaps.Average())
            : user.AverageCycleLength;

        // Variability of the user's own cycle (population SD of the rolling window).
        var variation = 0;
        if (usedGaps.Count >= 2)
        {
            var mean = usedGaps.Average();
            var sd = Math.Sqrt(usedGaps.Average(g => (g - mean) * (g - mean)));
            variation = (int)Math.Round(sd);
        }

        // Average period length from cycles that have an end date.
        var periodLengths = cycles
            .Where(c => c.EndDate is not null)
            .Select(c => c.EndDate!.Value.DayNumber - c.StartDate.DayNumber + 1)
            .Where(len => len is > 0 and <= 14)
            .TakeLast(RollingWindow)
            .ToList();

        var averagePeriodLength = periodLengths.Count > 0
            ? (int)Math.Round(periodLengths.Average())
            : user.AveragePeriodLength;

        var lutealPhase = EstimateLutealPhase(averageCycleLength);

        if (starts.Count == 0)
        {
            return new PredictionDto(
                LastPeriodStart: null,
                NextPredictedPeriodStart: null,
                NextPeriodWindowStart: null,
                NextPeriodWindowEnd: null,
                CurrentCycleDay: null,
                DaysUntilNextPeriod: null,
                FertileWindowStart: null,
                FertileWindowEnd: null,
                EstimatedOvulationDate: null,
                PeakFertilityDate: null,
                AverageCycleLength: averageCycleLength,
                AveragePeriodLength: averagePeriodLength,
                LutealPhaseLength: lutealPhase,
                CycleLengthVariationDays: variation,
                CyclesUsedForAverage: 0,
                Method: MethodText,
                Disclaimer: DisclaimerText);
        }

        var lastStart = starts[^1];
        var nextStart = lastStart.AddDays(averageCycleLength);

        // Roll the prediction forward if it is already in the past
        // (e.g. the user has not logged a new cycle yet).
        while (nextStart < today)
            nextStart = nextStart.AddDays(averageCycleLength);

        var currentCycleDay = today >= lastStart
            ? today.DayNumber - lastStart.DayNumber + 1
            : (int?)null;

        var daysUntilNext = nextStart.DayNumber - today.DayNumber;

        // Ovulation ≈ next period − luteal phase. Fertile window = the 6 days
        // ending ON ovulation day (Wilcox).
        var ovulation = nextStart.AddDays(-lutealPhase);
        var fertileStart = ovulation.AddDays(-(FertileWindowDays - 1));
        var fertileEnd = ovulation;

        DateOnly? windowStart = variation > 0 ? nextStart.AddDays(-variation) : null;
        DateOnly? windowEnd = variation > 0 ? nextStart.AddDays(variation) : null;

        return new PredictionDto(
            LastPeriodStart: lastStart,
            NextPredictedPeriodStart: nextStart,
            NextPeriodWindowStart: windowStart,
            NextPeriodWindowEnd: windowEnd,
            CurrentCycleDay: currentCycleDay,
            DaysUntilNextPeriod: daysUntilNext,
            FertileWindowStart: fertileStart,
            FertileWindowEnd: fertileEnd,
            EstimatedOvulationDate: ovulation,
            PeakFertilityDate: ovulation,
            AverageCycleLength: averageCycleLength,
            AveragePeriodLength: averagePeriodLength,
            LutealPhaseLength: lutealPhase,
            CycleLengthVariationDays: variation,
            CyclesUsedForAverage: usedGaps.Count,
            Method: MethodText,
            Disclaimer: DisclaimerText);
    }
}
