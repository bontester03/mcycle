export interface Prediction {
  lastPeriodStart: string | null;
  nextPredictedPeriodStart: string | null;
  /** Prediction interval for the next period (±1 SD of the user's cycle length). */
  nextPeriodWindowStart: string | null;
  nextPeriodWindowEnd: string | null;
  currentCycleDay: number | null;
  daysUntilNextPeriod: number | null;
  /** 6-day fertile window ending on ovulation day (Wilcox et al. 1995/2000). */
  fertileWindowStart: string | null;
  fertileWindowEnd: string | null;
  estimatedOvulationDate: string | null;
  /** Day of peak conception probability (= ovulation day). */
  peakFertilityDate: string | null;
  averageCycleLength: number;
  averagePeriodLength: number;
  /** Days before next period that ovulation is estimated (luteal phase). */
  lutealPhaseLength: number;
  /** Rounded SD of the user's cycle length (0 until enough data). */
  cycleLengthVariationDays: number;
  cyclesUsedForAverage: number;
  method: string;
  disclaimer: string;
}
