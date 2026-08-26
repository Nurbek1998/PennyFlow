import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NavbarComponent } from './shared/components/navbar';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavbarComponent, CommonModule],
  template: `
    @if (authService.isLoggedIn()) {
      <app-navbar />
      <main class="main-content">
        <router-outlet />
      </main>
    } @else {
      <router-outlet />
    }
  `,
  styleUrl: './app.scss'
})
export class App {
  authService = inject(AuthService);

  constructor() {
    // Remove any token left in localStorage from the old storage scheme
    localStorage.removeItem('accessToken');
  }
}
