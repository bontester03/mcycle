namespace CycleCare.Application.DTOs;

public record PredictionDto(
    DateOnly? LastPeriodStart,
    DateOnly? NextPredictedPeriodStart,
    // Prediction interval for the next period (±1 SD of the user's own cycle length).
    DateOnly? NextPeriodWindowStart,
    DateOnly? NextPeriodWindowEnd,
    int? CurrentCycleDay,
    int? DaysUntilNextPeriod,
    // Fertile window: the 6 days ending on ovulation day (Wilcox et al. 1995/2000).
    DateOnly? FertileWindowStart,
    DateOnly? FertileWindowEnd,
    DateOnly? EstimatedOvulationDate,
    // Day of peak conception probability (= ovulation day, ~0.33 in Wilcox 1995).
    DateOnly? PeakFertilityDate,
    int AverageCycleLength,
    int AveragePeriodLength,
    // Days before the next period that ovulation is estimated (luteal phase, Bull et al. 2019).
    int LutealPhaseLength,
    // Rounded standard deviation of the user's cycle length (0 until enough data).
    int CycleLengthVariationDays,
    int CyclesUsedForAverage,
    string Method,
    string Disclaimer);
