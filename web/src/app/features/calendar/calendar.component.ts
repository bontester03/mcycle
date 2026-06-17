import { Component, computed, inject, signal } from '@angular/core';
import { forkJoin } from 'rxjs';
import { CycleService } from '../../core/services/cycle.service';
import { PredictionService } from '../../core/services/prediction.service';
import { Prediction } from '../../core/models/prediction.models';
import { addDays, parseIso, toIsoDate, todayIso } from '../../core/utils/date.utils';

interface Cell {
  iso: string | null;
  day: number;
  isPeriod: boolean;
  isPredicted: boolean;
  isFertile: boolean;
  isToday: boolean;
}

@Component({
  selector: 'app-calendar',
  standalone: true,
  template: `
    <div class="d-flex align-items-center justify-content-between mb-3">
      <h1 class="h4 mb-0">Calendar</h1>
      <div class="btn-group">
        <button class="btn btn-sm btn-outline-secondary" (click)="move(-1)"><i class="bi bi-chevron-left"></i></button>
        <button class="btn btn-sm btn-outline-secondary" (click)="move(1)"><i class="bi bi-chevron-right"></i></button>
      </div>
    </div>

    <div class="cc-card p-3">
      <div class="text-center fw-semibold mb-2">{{ monthLabel() }}</div>

      <div class="cc-calendar mb-1">
        @for (d of weekdays; track d) {
          <div class="text-center text-muted" style="font-size: 0.7rem;">{{ d }}</div>
        }
      </div>

      <div class="cc-calendar">
        @for (cell of cells(); track $index) {
          <div class="cc-cal-cell"
               [class.cc-cal-empty]="!cell.iso"
               [class.cc-cal-period]="cell.isPeriod"
               [class.cc-cal-fertile]="cell.isFertile && !cell.isPeriod"
               [class.cc-cal-predicted]="cell.isPredicted && !cell.isPeriod"
               [class.cc-cal-today]="cell.isToday">
            @if (cell.iso) { <span>{{ cell.day }}</span> }
          </div>
        }
      </div>
    </div>

    <div class="d-flex flex-wrap gap-3 mt-3 px-1" style="font-size: 0.78rem;">
      <span><span class="cc-cal-cell cc-cal-period d-inline-block align-middle me-1" style="width:14px;height:14px;"></span>Period</span>
      <span><span class="cc-cal-cell cc-cal-fertile d-inline-block align-middle me-1" style="width:14px;height:14px;"></span>Fertile</span>
      <span><span class="cc-cal-cell cc-cal-predicted d-inline-block align-middle me-1" style="width:14px;height:14px;"></span>Predicted</span>
    </div>
  `
})
export class CalendarComponent {
  private readonly cycles = inject(CycleService);
  private readonly predictions = inject(PredictionService);

  readonly weekdays = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

  private readonly periodDates = signal<Set<string>>(new Set());
  private readonly predictedDates = signal<Set<string>>(new Set());
  private readonly fertileDates = signal<Set<string>>(new Set());

  // First day of the currently displayed month.
  readonly viewMonth = signal<Date>(this.startOfMonth(new Date()));

  readonly monthLabel = computed(() =>
    this.viewMonth().toLocaleDateString('en-GB', { month: 'long', year: 'numeric' }));

  readonly cells = computed<Cell[]>(() => {
    const month = this.viewMonth();
    const year = month.getFullYear();
    const m = month.getMonth();
    const first = new Date(year, m, 1);
    // Monday-based offset.
    const offset = (first.getDay() + 6) % 7;
    const daysInMonth = new Date(year, m + 1, 0).getDate();
    const today = todayIso();

    const cells: Cell[] = [];
    for (let i = 0; i < offset; i++) {
      cells.push({ iso: null, day: 0, isPeriod: false, isPredicted: false, isFertile: false, isToday: false });
    }
    for (let d = 1; d <= daysInMonth; d++) {
      const iso = toIsoDate(new Date(year, m, d));
      cells.push({
        iso,
        day: d,
        isPeriod: this.periodDates().has(iso),
        isPredicted: this.predictedDates().has(iso),
        isFertile: this.fertileDates().has(iso),
        isToday: iso === today
      });
    }
    return cells;
  });

  constructor() {
    forkJoin({
      cycles: this.cycles.getCycles(),
      prediction: this.predictions.getPrediction()
    }).subscribe(({ cycles, prediction }) => {
      const period = new Set<string>();
      for (const c of cycles) {
        for (const log of c.logs) {
          if (log.flowIntensity !== 'None') period.add(log.date);
        }
        // Fill any explicit start–end range too.
        if (c.endDate) {
          for (let day = c.startDate; day <= c.endDate; day = addDays(day, 1)) period.add(day);
        }
      }
      this.periodDates.set(period);
      this.applyPrediction(prediction);
    });
  }

  private applyPrediction(p: Prediction): void {
    const predicted = new Set<string>();
    if (p.nextPredictedPeriodStart) {
      for (let i = 0; i < p.averagePeriodLength; i++) {
        predicted.add(addDays(p.nextPredictedPeriodStart, i));
      }
    }
    this.predictedDates.set(predicted);

    const fertile = new Set<string>();
    if (p.fertileWindowStart && p.fertileWindowEnd) {
      for (let day = p.fertileWindowStart; day <= p.fertileWindowEnd; day = addDays(day, 1)) {
        fertile.add(day);
      }
    }
    this.fertileDates.set(fertile);
  }

  move(delta: number): void {
    const d = new Date(this.viewMonth());
    d.setMonth(d.getMonth() + delta);
    this.viewMonth.set(this.startOfMonth(d));
  }

  private startOfMonth(d: Date): Date {
    return new Date(d.getFullYear(), d.getMonth(), 1);
  }
}
