import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PredictionService } from '../../core/services/prediction.service';
import { Prediction } from '../../core/models/prediction.models';
import { AlertComponent } from '../../shared/components/alert.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [DatePipe, RouterLink, AlertComponent],
  template: `
    @if (loading()) {
      <div class="text-center py-5"><div class="spinner-border text-secondary"></div></div>
    } @else if (prediction()) {
      @if (prediction(); as p) {
      <div class="cc-card p-4 mb-3 text-center">
        <div class="cc-ring" [style.background]="ringGradient()">
          <div class="bg-white rounded-circle d-grid" style="width: 78%; height: 78%; place-items:center;">
            @if (p.currentCycleDay !== null) {
              <div>
                <div class="text-muted small text-uppercase">Cycle day</div>
                <div class="display-4 fw-bold text-primary lh-1">{{ p.currentCycleDay }}</div>
                <div class="text-muted small">of ~{{ p.averageCycleLength }}</div>
              </div>
            } @else {
              <div class="text-muted small px-3">Log a period to start tracking</div>
            }
          </div>
        </div>

        @if (p.daysUntilNextPeriod !== null) {
          <div class="mt-3">
            <span class="badge rounded-pill text-bg-light fs-6 fw-normal px-3 py-2">
              @if (p.daysUntilNextPeriod === 0) {
                Period expected <strong class="text-primary ms-1">today</strong>
              } @else {
                Next period in <strong class="text-primary mx-1">{{ p.daysUntilNextPeriod }}</strong> day(s)
              }
            </span>
          </div>
        }
      </div>

      <div class="row g-3 mb-3">
        <div class="col-6">
          <div class="cc-card p-3 h-100">
            <div class="text-muted small"><i class="bi bi-droplet-half text-primary me-1"></i>Next period</div>
            <div class="fw-semibold mt-1">{{ p.nextPredictedPeriodStart ? (p.nextPredictedPeriodStart | date: 'EEE, d MMM') : '—' }}</div>
            @if (p.nextPeriodWindowStart && p.nextPeriodWindowEnd) {
              <div class="text-muted" style="font-size:0.7rem;">
                likely {{ p.nextPeriodWindowStart | date: 'd MMM' }} – {{ p.nextPeriodWindowEnd | date: 'd MMM' }} (±{{ p.cycleLengthVariationDays }}d)
              </div>
            }
          </div>
        </div>
        <div class="col-6">
          <div class="cc-card p-3 h-100">
            <div class="text-muted small"><i class="bi bi-flower1 text-primary me-1"></i>Fertile window</div>
            <div class="fw-semibold mt-1">
              @if (p.fertileWindowStart && p.fertileWindowEnd) {
                {{ p.fertileWindowStart | date: 'd MMM' }} – {{ p.fertileWindowEnd | date: 'd MMM' }}
              } @else { — }
            </div>
            <div class="text-muted" style="font-size:0.7rem;">6-day window to ovulation</div>
          </div>
        </div>
        <div class="col-6">
          <div class="cc-card p-3 h-100">
            <div class="text-muted small"><i class="bi bi-egg text-primary me-1"></i>Est. ovulation</div>
            <div class="fw-semibold mt-1">{{ p.estimatedOvulationDate ? (p.estimatedOvulationDate | date: 'd MMM') : '—' }}</div>
            <div class="text-muted" style="font-size:0.7rem;">peak fertility · ~{{ p.lutealPhaseLength }}d before period</div>
          </div>
        </div>
        <div class="col-6">
          <div class="cc-card p-3 h-100">
            <div class="text-muted small"><i class="bi bi-graph-up text-primary me-1"></i>Avg. cycle</div>
            <div class="fw-semibold mt-1">{{ p.averageCycleLength }} days</div>
            <div class="text-muted" style="font-size:0.7rem;">from {{ p.cyclesUsedForAverage }} logged gap(s)</div>
          </div>
        </div>
      </div>

      <a routerLink="/log" class="btn btn-primary w-100 py-2 mb-3">
        <i class="bi bi-plus-circle me-1"></i> Log today
      </a>

      <div class="text-center mb-2">
        <a routerLink="/how-it-works" class="link-primary text-decoration-none" style="font-size: 0.78rem;">
          <i class="bi bi-info-circle me-1"></i>How are these predictions calculated?
        </a>
      </div>
      <p class="text-muted text-center" style="font-size: 0.72rem;">{{ p.disclaimer }}</p>
      }
    } @else {
      <app-alert [message]="error()" />
    }
  `
})
export class DashboardComponent {
  private readonly predictions = inject(PredictionService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly prediction = signal<Prediction | null>(null);

  // Build a conic gradient that fills proportionally to the current cycle day.
  readonly ringGradient = computed(() => {
    const p = this.prediction();
    if (!p || p.currentCycleDay === null) {
      return 'conic-gradient(#e6e0e3 0deg 360deg)';
    }
    const pct = Math.min(p.currentCycleDay / Math.max(p.averageCycleLength, 1), 1);
    const deg = Math.round(pct * 360);
    return `conic-gradient(var(--cc-primary) 0deg ${deg}deg, #efe6ec ${deg}deg 360deg)`;
  });

  constructor() {
    this.predictions.getPrediction().subscribe({
      next: (p) => {
        this.prediction.set(p);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load your predictions.');
        this.loading.set(false);
      }
    });
  }
}
