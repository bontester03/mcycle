import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { AccountService } from '../../core/services/account.service';
import { AlertComponent } from '../../shared/components/alert.component';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [DatePipe, RouterLink, AlertComponent],
  template: `
    <h1 class="h4 mb-3">Settings</h1>
    <app-alert [message]="error()" />

    @if (user(); as u) {
      <div class="cc-card p-4 mb-3">
        <h2 class="h6 text-muted mb-3">Account</h2>
        <div class="d-flex justify-content-between py-1"><span class="text-muted">Name</span><span class="fw-medium">{{ u.name }}</span></div>
        <div class="d-flex justify-content-between py-1"><span class="text-muted">Email</span><span class="fw-medium">{{ u.email }}</span></div>
        <div class="d-flex justify-content-between py-1"><span class="text-muted">Member since</span><span class="fw-medium">{{ u.createdAt | date: 'MMM yyyy' }}</span></div>
      </div>

      <div class="cc-card p-4 mb-3">
        <h2 class="h6 text-muted mb-3">Your averages</h2>
        <div class="d-flex justify-content-between py-1"><span class="text-muted">Cycle length</span><span class="fw-medium">{{ u.averageCycleLength }} days</span></div>
        <div class="d-flex justify-content-between py-1"><span class="text-muted">Period length</span><span class="fw-medium">{{ u.averagePeriodLength }} days</span></div>
      </div>
    }

    <a routerLink="/how-it-works" class="cc-card p-3 mb-3 d-flex align-items-center justify-content-between text-decoration-none text-reset">
      <span><i class="bi bi-info-circle text-primary me-2"></i>How predictions work</span>
      <i class="bi bi-chevron-right text-muted"></i>
    </a>

    <button class="btn btn-outline-secondary w-100 mb-3" (click)="logout()">
      <i class="bi bi-box-arrow-right me-1"></i> Sign out
    </button>

    <div class="cc-card p-4 border border-danger-subtle">
      <h2 class="h6 text-danger mb-2">Danger zone</h2>
      <p class="text-muted small">Under UK GDPR you can permanently delete your account and all related data (right to erasure). This cannot be undone.</p>
      <button class="btn btn-danger w-100" [disabled]="busy()" (click)="deleteAccount()">
        Delete my account & all data
      </button>
    </div>

    <p class="text-muted text-center mt-4" style="font-size: 0.72rem;">
      CycleCare predictions are estimates based on your logged history and are not medical advice.
    </p>
  `
})
export class SettingsComponent {
  private readonly auth = inject(AuthService);
  private readonly account = inject(AccountService);
  private readonly router = inject(Router);

  readonly user = this.auth.user;
  readonly busy = signal(false);
  readonly error = signal<string | null>(null);

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/auth/login']);
  }

  deleteAccount(): void {
    if (!confirm('Permanently delete your account and ALL your data? This cannot be undone.')) return;
    this.busy.set(true);
    this.account.deleteAccount().subscribe({
      next: () => {
        this.auth.logout();
        this.router.navigate(['/auth/register']);
      },
      error: () => {
        this.error.set('Could not delete your account. Please try again.');
        this.busy.set(false);
      }
    });
  }
}
