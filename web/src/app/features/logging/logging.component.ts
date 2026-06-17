import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { CycleService } from '../../core/services/cycle.service';
import { ALL_SYMPTOMS, Cycle, FLOW_INTENSITIES, FlowIntensity, Symptom } from '../../core/models/cycle.models';
import { todayIso } from '../../core/utils/date.utils';
import { AlertComponent } from '../../shared/components/alert.component';
import { SymptomLabelPipe } from '../../shared/pipes/symptom-label.pipe';

@Component({
  selector: 'app-logging',
  standalone: true,
  imports: [ReactiveFormsModule, AlertComponent, SymptomLabelPipe],
  template: `
    <h1 class="h4 mb-3">Log</h1>
    <app-alert [message]="error()" type="danger" />
    <app-alert [message]="success()" type="success" />

    <!-- Start a new period -->
    <div class="cc-card p-4 mb-4">
      <h2 class="h6 mb-3"><i class="bi bi-droplet-fill text-primary me-2"></i>Start a new period</h2>
      <form [formGroup]="cycleForm" (ngSubmit)="startCycle()">
        <div class="mb-3">
          <label class="form-label small">First day of period</label>
          <input type="date" class="form-control" formControlName="startDate" [max]="today" />
        </div>
        <div class="mb-3">
          <label class="form-label small">Notes (optional)</label>
          <textarea class="form-control" rows="2" formControlName="notes"></textarea>
        </div>
        <button class="btn btn-primary w-100" [disabled]="cycleForm.invalid || busy()">Start period</button>
      </form>
    </div>

    <!-- Daily log -->
    <div class="cc-card p-4">
      <h2 class="h6 mb-3"><i class="bi bi-journal-plus text-primary me-2"></i>Daily entry</h2>

      @if (!targetCycle()) {
        <p class="text-muted small mb-0">Start a period above before adding daily entries.</p>
      } @else {
        <form [formGroup]="logForm" (ngSubmit)="addLog()">
          <div class="mb-3">
            <label class="form-label small">Date</label>
            <input type="date" class="form-control" formControlName="date" [max]="today" />
          </div>

          <div class="mb-3">
            <label class="form-label small d-block">Flow</label>
            <div class="btn-group w-100" role="group">
              @for (flow of flows; track flow) {
                <input type="radio" class="btn-check" name="flow" [id]="'flow-' + flow"
                       [value]="flow" formControlName="flowIntensity" />
                <label class="btn btn-outline-primary btn-sm" [for]="'flow-' + flow">{{ flow }}</label>
              }
            </div>
          </div>

          <div class="mb-3">
            <label class="form-label small">Mood</label>
            <input class="form-control" formControlName="mood" placeholder="e.g. Calm, Irritable, Happy" />
          </div>

          <div class="mb-3">
            <label class="form-label small d-block">Symptoms</label>
            <div class="d-flex flex-wrap gap-2">
              @for (s of symptoms; track s) {
                <input type="checkbox" class="btn-check" [id]="'sym-' + s"
                       [checked]="selectedSymptoms().has(s)" (change)="toggleSymptom(s)" />
                <label class="btn btn-outline-secondary btn-sm rounded-pill" [for]="'sym-' + s">
                  {{ s | symptomLabel }}
                </label>
              }
            </div>
          </div>

          <div class="mb-3">
            <label class="form-label small">Notes</label>
            <textarea class="form-control" rows="2" formControlName="notes"></textarea>
          </div>

          <button class="btn btn-primary w-100" [disabled]="logForm.invalid || busy()">Save entry</button>
        </form>
      }
    </div>
  `
})
export class LoggingComponent {
  private readonly fb = inject(FormBuilder);
  private readonly cycles = inject(CycleService);
  private readonly router = inject(Router);

  readonly today = todayIso();
  readonly flows = FLOW_INTENSITIES;
  readonly symptoms = ALL_SYMPTOMS;

  readonly busy = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);
  readonly targetCycle = signal<Cycle | null>(null);
  readonly selectedSymptoms = signal<Set<Symptom>>(new Set());

  readonly cycleForm = this.fb.nonNullable.group({
    startDate: [this.today, [Validators.required]],
    notes: ['']
  });

  readonly logForm = this.fb.nonNullable.group({
    date: [this.today, [Validators.required]],
    flowIntensity: ['Medium' as FlowIntensity, [Validators.required]],
    mood: [''],
    notes: ['']
  });

  constructor() {
    this.loadLatestCycle();
  }

  private loadLatestCycle(): void {
    // Cycles come back newest-first from the API.
    this.cycles.getCycles().subscribe((list) => this.targetCycle.set(list[0] ?? null));
  }

  toggleSymptom(s: Symptom): void {
    const next = new Set(this.selectedSymptoms());
    next.has(s) ? next.delete(s) : next.add(s);
    this.selectedSymptoms.set(next);
  }

  startCycle(): void {
    if (this.cycleForm.invalid) return;
    this.busy.set(true);
    this.reset();

    this.cycles.createCycle(this.cycleForm.getRawValue()).subscribe({
      next: () => {
        this.success.set('Period logged. Track how you feel each day below.');
        this.busy.set(false);
        this.loadLatestCycle();
      },
      error: (err) => this.fail(err)
    });
  }

  addLog(): void {
    const cycle = this.targetCycle();
    if (!cycle || this.logForm.invalid) return;
    this.busy.set(true);
    this.reset();

    this.cycles.addLog(cycle.id, {
      ...this.logForm.getRawValue(),
      symptoms: Array.from(this.selectedSymptoms())
    }).subscribe({
      next: () => {
        this.success.set('Entry saved.');
        this.busy.set(false);
        this.selectedSymptoms.set(new Set());
      },
      error: (err) => this.fail(err)
    });
  }

  private reset(): void {
    this.error.set(null);
    this.success.set(null);
  }

  private fail(err: { error?: { detail?: string } }): void {
    this.error.set(err.error?.detail ?? 'Something went wrong. Please try again.');
    this.busy.set(false);
  }
}
