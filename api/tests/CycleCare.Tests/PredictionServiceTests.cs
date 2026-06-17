using CycleCare.Application.Services;
using CycleCare.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace CycleCare.Tests;

public class PredictionServiceTests
{
    private static User NewUser(int cycle = 28, int period = 5) =>
        new() { AverageCycleLength = cycle, AveragePeriodLength = period };

    private static Cycle CycleStarting(DateOnly start, DateOnly? end = null) =>
        new() { StartDate = start, EndDate = end };

    [Fact]
    public void NoCycles_FallsBackToUserAverages_AndReturnsNulls()
    {
        var user = NewUser(30, 6);
        var today = new DateOnly(2026, 6, 17);

        var result = PredictionService.Calculate(user, Array.Empty<Cycle>(), today);

        result.NextPredictedPeriodStart.Should().BeNull();
        result.EstimatedOvulationDate.Should().BeNull();
        result.CurrentCycleDay.Should().BeNull();
        result.AverageCycleLength.Should().Be(30);
        result.AveragePeriodLength.Should().Be(6);
        result.CyclesUsedForAverage.Should().Be(0);
        result.CycleLengthVariationDays.Should().Be(0);
    }

    [Theory]
    [InlineData(24, 12)] // 12.4 + 0.11*(-4.5) ≈ 11.9 -> 12
    [InlineData(28, 12)] // ≈ 12.35 -> 12
    [InlineData(29, 12)] // ≈ 12.46 -> 12
    [InlineData(33, 13)] // ≈ 12.9  -> 13 (matches Bull et al. 31–35d bin)
    [InlineData(40, 14)] // ≈ 13.7  -> 14
    public void EstimateLutealPhase_MatchesBull2019Fit(int cycleLength, int expected)
    {
        PredictionService.EstimateLutealPhase(cycleLength).Should().Be(expected);
    }

    [Fact]
    public void SingleCycle_UsesUserAverage_AndLutealBasedOvulation()
    {
        var user = NewUser(28);
        var today = new DateOnly(2026, 6, 10);
        var cycles = new[] { CycleStarting(new DateOnly(2026, 6, 1)) };

        var result = PredictionService.Calculate(user, cycles, today);

        result.LastPeriodStart.Should().Be(new DateOnly(2026, 6, 1));
        result.NextPredictedPeriodStart.Should().Be(new DateOnly(2026, 6, 29));
        result.LutealPhaseLength.Should().Be(12);
        result.EstimatedOvulationDate.Should().Be(new DateOnly(2026, 6, 17)); // 29 Jun − 12
        result.CurrentCycleDay.Should().Be(10);
        result.DaysUntilNextPeriod.Should().Be(19);
        // Only one cycle -> no variability data yet.
        result.CycleLengthVariationDays.Should().Be(0);
        result.NextPeriodWindowStart.Should().BeNull();
    }

    [Fact]
    public void FertileWindow_IsSixDaysEndingOnOvulation_Wilcox()
    {
        var user = NewUser(28);
        var today = new DateOnly(2026, 6, 5);
        var cycles = new[] { CycleStarting(new DateOnly(2026, 6, 1)) };

        var result = PredictionService.Calculate(user, cycles, today);

        var ovulation = result.EstimatedOvulationDate!.Value;           // 17 Jun
        result.FertileWindowEnd.Should().Be(ovulation);                 // ends ON ovulation
        result.FertileWindowStart.Should().Be(ovulation.AddDays(-5));   // 6-day window
        result.PeakFertilityDate.Should().Be(ovulation);
        // Window spans exactly 6 days inclusive.
        (result.FertileWindowEnd!.Value.DayNumber - result.FertileWindowStart!.Value.DayNumber + 1)
            .Should().Be(6);
    }

    [Fact]
    public void MultipleCycles_AveragesGaps_AndComputesVariationWindow()
    {
        var user = NewUser(28);
        var today = new DateOnly(2026, 4, 5);
        // Gaps of 30 and 28 -> average 29, SD = 1.
        var cycles = new[]
        {
            CycleStarting(new DateOnly(2026, 2, 1)),
            CycleStarting(new DateOnly(2026, 3, 3)), // +30
            CycleStarting(new DateOnly(2026, 3, 31)) // +28
        };

        var result = PredictionService.Calculate(user, cycles, today);

        result.AverageCycleLength.Should().Be(29);
        result.CyclesUsedForAverage.Should().Be(2);
        result.NextPredictedPeriodStart.Should().Be(new DateOnly(2026, 4, 29)); // 31 Mar + 29
        result.CycleLengthVariationDays.Should().Be(1);
        result.NextPeriodWindowStart.Should().Be(new DateOnly(2026, 4, 28)); // −1 SD
        result.NextPeriodWindowEnd.Should().Be(new DateOnly(2026, 4, 30));   // +1 SD
    }

    [Fact]
    public void PastPrediction_RollsForwardPastToday()
    {
        var user = NewUser(28);
        var today = new DateOnly(2026, 6, 17);
        var cycles = new[] { CycleStarting(new DateOnly(2026, 4, 1)) };

        var result = PredictionService.Calculate(user, cycles, today);

        result.NextPredictedPeriodStart!.Value.Should().BeOnOrAfter(today);
        result.DaysUntilNextPeriod.Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void AveragePeriodLength_ComputedFromCompletedCycles()
    {
        var user = NewUser(28, 5);
        var today = new DateOnly(2026, 6, 20);
        var cycles = new[]
        {
            CycleStarting(new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 6)), // 6 days
            CycleStarting(new DateOnly(2026, 5, 29), new DateOnly(2026, 6, 2)) // 5 days
        };

        var result = PredictionService.Calculate(user, cycles, today);

        result.AveragePeriodLength.Should().Be(6); // (6+5)/2 = 5.5 -> 6
    }
}
