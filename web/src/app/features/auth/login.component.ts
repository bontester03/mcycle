import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { AlertComponent } from '../../shared/components/alert.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, AlertComponent],
  template: `
    <div class="d-flex flex-column min-vh-100 justify-content-center p-4" style="max-width: 460px; margin: 0 auto;">
      <div class="text-center mb-4">
        <div class="display-5">🌸</div>
        <h1 class="h3 fw-semibold text-primary mb-1">CycleCare</h1>
        <p class="text-muted small mb-0">Your private cycle companion</p>
      </div>

      <div class="cc-card p-4">
        <h2 class="h5 mb-3">Welcome back</h2>
        <app-alert [message]="error()" />

        <form [formGroup]="form" (ngSubmit)="submit()">
          <div class="mb-3">
            <label class="form-label small">Email</label>
            <input type="email" class="form-control" formControlName="email" autocomplete="email" placeholder="you@example.com" />
          </div>
          <div class="mb-3">
            <label class="form-label small">Password</label>
            <input type="password" class="form-control" formControlName="password" autocomplete="current-password" placeholder="••••••••" />
          </div>
          <button type="submit" class="btn btn-primary w-100" [disabled]="form.invalid || loading()">
            {{ loading() ? 'Signing in…' : 'Sign in' }}
          </button>
        </form>

        <p class="text-center small text-muted mt-3 mb-0">
          New here? <a routerLink="/auth/register" class="link-primary text-decoration-none">Create an account</a>
        </p>
      </div>

      <p class="text-center text-muted mt-3" style="font-size: 0.72rem;">
        Demo login: <strong>demo&#64;cyclecare.app</strong> / <strong>Demo1234!</strong>
      </p>
    </div>
  `
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  submit(): void {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.error.set(null);

    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err: HttpErrorResponse) => {
        this.error.set(err.error?.detail ?? 'Unable to sign in. Please check your details.');
        this.loading.set(false);
      }
    });
  }
}
