import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { ThemeService } from '../../core/services/theme.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav class="navbar">
      <div class="brand">
        <div class="brand-icon">
          <svg width="32" height="32" viewBox="0 0 32 32" fill="none" xmlns="http://www.w3.org/2000/svg">
            <rect width="32" height="32" rx="9" fill="var(--accent)"/>
            <polyline points="6,23 11,16 16,19 21,12 26,9"
              stroke="white" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" fill="none"/>
            <circle cx="26" cy="9" r="2.5" fill="white"/>
          </svg>
        </div>
        <span class="brand-name">Flux</span>
      </div>

      <span class="nav-section-label">Menu</span>

      <div class="nav-links">
        <a routerLink="/dashboard" routerLinkActive="active" class="nav-link">
          <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/>
            <rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>
          </svg>
          Dashboard
        </a>
        <a routerLink="/expenses" routerLinkActive="active" class="nav-link">
          <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/>
            <polyline points="14 2 14 8 20 8"/>
            <line x1="16" y1="13" x2="8" y2="13"/>
            <line x1="16" y1="17" x2="8" y2="17"/>
            <polyline points="10 9 9 9 8 9"/>
          </svg>
          Transactions
        </a>
      </div>

      <div class="nav-divider"></div>

      <div class="nav-bottom">
        <button class="btn-theme" (click)="themeService.toggle()"
          [title]="themeService.isDark() ? 'Switch to light mode' : 'Switch to dark mode'">
          @if (themeService.isDark()) {
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <circle cx="12" cy="12" r="5"/>
              <line x1="12" y1="1" x2="12" y2="3"/>
              <line x1="12" y1="21" x2="12" y2="23"/>
              <line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/>
              <line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/>
              <line x1="1" y1="12" x2="3" y2="12"/>
              <line x1="21" y1="12" x2="23" y2="12"/>
              <line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/>
              <line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/>
            </svg>
            Light Mode
          } @else {
            <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"/>
            </svg>
            Dark Mode
          }
        </button>
        <button class="btn-logout" (click)="logout()">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/>
            <polyline points="16,17 21,12 16,7"/>
            <line x1="21" y1="12" x2="9" y2="12"/>
          </svg>
          Sign out
        </button>
      </div>
    </nav>
  `,
  styles: [`
    .navbar {
      width: var(--sidebar-width);
      height: 100vh;
      background: var(--sidebar-bg);
      border-right: 1px solid var(--sidebar-border);
      display: flex;
      flex-direction: column;
      padding: 1.5rem 1.125rem;
      position: fixed;
      left: 0;
      top: 0;
      box-shadow: var(--sidebar-shadow);
      transition: background-color 0.25s ease, border-color 0.25s ease;
    }

    .brand {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.375rem 0.75rem;
      margin-bottom: 1.75rem;
    }

    .brand-icon {
      display: flex;
      align-items: center;
      flex-shrink: 0;
    }

    .brand-name {
      font-size: 1.25rem;
      font-weight: 700;
      color: var(--text-primary);
      letter-spacing: -0.04em;
      font-family: 'Plus Jakarta Sans', 'Inter', sans-serif;
      transition: color 0.2s ease;
    }

    .nav-section-label {
      font-size: 0.6875rem;
      font-weight: 600;
      color: var(--text-muted);
      text-transform: uppercase;
      letter-spacing: 0.08em;
      padding: 0 0.875rem;
      margin-bottom: 0.375rem;
    }

    .nav-links {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
      flex: 1;
    }

    .nav-link {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.6875rem 0.875rem;
      border-radius: 10px;
      text-decoration: none;
      color: var(--text-muted);
      font-size: 0.875rem;
      font-weight: 500;
      transition: all 0.18s;
    }

    .nav-link:hover {
      background: var(--bg-raised);
      color: var(--text-secondary);
    }

    .nav-link.active {
      background: var(--accent-soft);
      color: var(--accent);
      font-weight: 600;
    }

    .nav-divider {
      height: 1px;
      background: var(--border);
      margin: 0.75rem 0;
      opacity: 0.6;
    }

    .nav-bottom {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }

    .btn-theme {
      display: flex;
      align-items: center;
      gap: 0.625rem;
      padding: 0.6875rem 0.875rem;
      border-radius: 10px;
      border: none;
      background: none;
      color: var(--text-muted);
      font-size: 0.875rem;
      font-weight: 500;
      cursor: pointer;
      width: 100%;
      transition: all 0.18s;
      font-family: inherit;
      text-align: left;
    }

    .btn-theme:hover {
      background: var(--accent-soft);
      color: var(--accent);
    }

    .btn-logout {
      display: flex;
      align-items: center;
      gap: 0.625rem;
      padding: 0.6875rem 0.875rem;
      border-radius: 10px;
      border: none;
      background: none;
      color: var(--text-muted);
      font-size: 0.875rem;
      font-weight: 500;
      cursor: pointer;
      width: 100%;
      transition: all 0.18s;
      font-family: inherit;
      text-align: left;
    }

    .btn-logout:hover {
      background: var(--expense-soft);
      color: var(--expense);
    }
  `]
})
export class NavbarComponent {
  private authService = inject(AuthService);
  themeService = inject(ThemeService);

  logout() {
    this.authService.logout();
  }
}
