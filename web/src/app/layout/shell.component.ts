import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/services/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="cc-shell">
      <header class="navbar sticky-top bg-white shadow-sm px-3 py-2">
        <div class="container-fluid p-0 d-flex align-items-center justify-content-between">
          <a routerLink="/dashboard" class="d-flex align-items-center text-decoration-none">
            <span class="fs-4 me-2">🌸</span>
            <span class="fw-semibold text-primary">CycleCare</span>
          </a>
          <div class="d-flex align-items-center">
            <span class="text-muted small d-none d-sm-inline me-3">Hi, {{ user()?.name }}</span>
            <a routerLink="/how-it-works" class="btn btn-sm btn-outline-secondary me-2 d-flex align-items-center"
               aria-label="How it works">
              <i class="bi bi-info-circle"></i>
            </a>
            <button type="button" class="btn btn-sm btn-outline-secondary d-flex align-items-center"
                    (click)="logout()" aria-label="Sign out">
              <i class="bi bi-box-arrow-right"></i>
              <span class="ms-1 d-none d-sm-inline">Sign out</span>
            </button>
          </div>
        </div>
      </header>

      <main class="container py-3" style="max-width: 720px;">
        <router-outlet />
      </main>

      <nav class="cc-bottom-nav d-flex">
        <a routerLink="/dashboard" routerLinkActive="active">
          <i class="bi bi-house-heart"></i>Home
        </a>
        <a routerLink="/calendar" routerLinkActive="active">
          <i class="bi bi-calendar3"></i>Calendar
        </a>
        <a routerLink="/log" routerLinkActive="active">
          <i class="bi bi-plus-circle"></i>Log
        </a>
        <a routerLink="/history" routerLinkActive="active">
          <i class="bi bi-clock-history"></i>History
        </a>
        <a routerLink="/settings" routerLinkActive="active">
          <i class="bi bi-gear"></i>Settings
        </a>
      </nav>
    </div>
  `
})
export class ShellComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  readonly user = this.auth.user;

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/auth/login']);
  }
}
