import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { CycleService } from '../../core/services/cycle.service';
import { Cycle } from '../../core/models/cycle.models';
import { daysBetween } from '../../core/utils/date.utils';
import { AlertComponent } from '../../shared/components/alert.component';

@Component({
  selector: 'app-history',
  standalone: true,
  imports: [DatePipe, AlertComponent],
  template: `
    <h1 class="h4 mb-3">History</h1>
    <app-alert [message]="error()" />

    @if (loading()) {
      <div class="text-center py-5"><div class="spinner-border text-secondary"></div></div>
    } @else {
      <div class="row g-3 mb-4">
        <div class="col-6">
          <div class="cc-card p-3 text-center">
            <div class="h3 mb-0 text-primary">{{ cycles().length }}</div>
            <div class="text-muted small">Cycles logged</div>
          </div>
        </div>
        <div class="col-6">
          <div class="cc-card p-3 text-center">
            <div class="h3 mb-0 text-primary">{{ avgCycleLength() ?? '—' }}</div>
            <div class="text-muted small">Avg. cycle (days)</div>
          </div>
        </div>
      </div>

      @if (cycles().length === 0) {
        <p class="text-muted text-center">No cycles yet. Log your first period from the Log tab.</p>
      }

      @for (c of cycles(); track c.id) {
        <div class="cc-card p-3 mb-3">
          <div class="d-flex justify-content-between align-items-start">
            <div>
              <div class="fw-semibold">{{ c.startDate | date: 'd MMM yyyy' }}</div>
              <div class="text-muted small">
                @if (c.endDate) {
                  to {{ c.endDate | date: 'd MMM yyyy' }} · {{ c.lengthInDays }} day period
                } @else {
                  Ongoing
                }
              </div>
            </div>
            <div class="text-end">
              <span class="badge text-bg-light">{{ c.logs.length }} log(s)</span>
            </div>
          </div>

          @if (c.logs.length) {
            <div class="d-flex flex-wrap gap-1 mt-2">
              @for (log of c.logs; track log.id) {
                <span class="cc-flow-dot"
                      [class.cc-flow-none]="log.flowIntensity === 'None'"
                      [class.cc-flow-light]="log.flowIntensity === 'Light'"
                      [class.cc-flow-medium]="log.flowIntensity === 'Medium'"
                      [class.cc-flow-heavy]="log.flowIntensity === 'Heavy'"
                      [title]="log.date + ' · ' + log.flowIntensity"></span>
              }
            </div>
          }

          @if (c.notes) { <p class="text-muted small mt-2 mb-0">{{ c.notes }}</p> }

          <div class="mt-2 pt-2 border-top d-flex gap-2">
            @if (!c.endDate) {
              <button class="btn btn-sm btn-outline-primary" (click)="endToday(c)">End today</button>
            }
            <button class="btn btn-sm btn-outline-danger" (click)="remove(c)">Delete</button>
          </div>
        </div>
      }
    }
  `
})
export class HistoryComponent {
  private readonly cycleService = inject(CycleService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly cycles = signal<Cycle[]>([]);

  readonly avgCycleLength = computed(() => {
    const sorted = [...this.cycles()].sort((a, b) => a.startDate.localeCompare(b.startDate));
    if (sorted.length < 2) return null;
    let total = 0;
    for (let i = 1; i < sorted.length; i++) total += daysBetween(sorted[i - 1].startDate, sorted[i].startDate);
    return Math.round(total / (sorted.length - 1));
  });

  constructor() {
    this.load();
  }

  private load(): void {
    this.cycleService.getCycles().subscribe({
      next: (list) => {
        this.cycles.set(list);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load your history.');
        this.loading.set(false);
      }
    });
  }

  endToday(c: Cycle): void {
    const today = new Date().toISOString().slice(0, 10);
    this.cycleService.updateCycle(c.id, { startDate: c.startDate, endDate: today, notes: c.notes }).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not update the cycle.')
    });
  }

  remove(c: Cycle): void {
    if (!confirm('Delete this cycle and all its logs?')) return;
    this.cycleService.deleteCycle(c.id).subscribe({
      next: () => this.cycles.set(this.cycles().filter((x) => x.id !== c.id)),
      error: () => this.error.set('Could not delete the cycle.')
    });
  }
}
