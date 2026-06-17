import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-alert',
  standalone: true,
  template: `
    @if (message) {
      <div class="alert alert-{{ type }} py-2 small mb-3" role="alert">{{ message }}</div>
    }
  `
})
export class AlertComponent {
  @Input() message: string | null = null;
  @Input() type: 'danger' | 'success' | 'warning' | 'info' = 'danger';
}
