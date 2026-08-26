import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly THEME_KEY = 'theme';

  isDark = signal(localStorage.getItem(this.THEME_KEY) === 'dark');

  constructor() {
    this.applyTheme(this.isDark());
  }

  toggle() {
    this.isDark.update(v => !v);
    this.applyTheme(this.isDark());
    localStorage.setItem(this.THEME_KEY, this.isDark() ? 'dark' : 'light');
  }

  private applyTheme(dark: boolean) {
    document.documentElement.classList.toggle('dark', dark);
  }
}
