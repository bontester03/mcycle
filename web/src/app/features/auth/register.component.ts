import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { AlertComponent } from '../../shared/components/alert.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, AlertComponent],
  template: `
    <div class="d-flex flex-column min-vh-100 justify-content-center p-4" style="max-width: 460px; margin: 0 auto;">
      <div class="text-center mb-4">
        <div class="display-6">🌸</div>
        <h1 class="h4 fw-semibold text-primary mb-0">Create your account</h1>
      </div>

      <div class="cc-card p-4">
        <app-alert [message]="error()" />

        <form [formGroup]="form" (ngSubmit)="submit()">
          <div class="mb-3">
            <label class="form-label small">Name</label>
            <input class="form-control" formControlName="name" autocomplete="name" />
          </div>
          <div class="mb-3">
            <label class="form-label small">Email</label>
            <input type="email" class="form-control" formControlName="email" autocomplete="email" />
          </div>
          <div class="mb-3">
            <label class="form-label small">Password</label>
            <input type="password" class="form-control" formControlName="password" autocomplete="new-password" />
            <div class="form-text">At least 8 characters.</div>
          </div>

          <div class="row g-2 mb-3">
            <div class="col-6">
              <label class="form-label small">Avg. cycle length</label>
              <div class="input-group">
                <input type="number" class="form-control" formControlName="averageCycleLength" min="20" max="45" />
                <span class="input-group-text">days</span>
              </div>
            </div>
            <div class="col-6">
              <label class="form-label small">Avg. period length</label>
              <div class="input-group">
                <input type="number" class="form-control" formControlName="averagePeriodLength" min="1" max="14" />
                <span class="input-group-text">days</span>
              </div>
            </div>
          </div>

          <button type="submit" class="btn btn-primary w-100" [disabled]="form.invalid || loading()">
            {{ loading() ? 'Creating…' : 'Create account' }}
          </button>
        </form>

        <p class="text-center small text-muted mt-3 mb-0">
          Already have an account?
          <a routerLink="/auth/login" class="link-primary text-decoration-none">Sign in</a>
        </p>
      </div>
    </div>
  `
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    averageCycleLength: [28, [Validators.min(20), Validators.max(45)]],
    averagePeriodLength: [5, [Validators.min(1), Validators.max(14)]]
  });

  submit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.error.set(null);

    this.auth.register(this.form.getRawValue()).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err: HttpErrorResponse) => {
        this.error.set(err.error?.detail ?? 'Unable to create account. Please try again.');
        this.loading.set(false);
      }
    });
  }
}
