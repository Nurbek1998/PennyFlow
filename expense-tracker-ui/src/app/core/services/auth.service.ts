import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest } from '../../shared/models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiBase = 'http://localhost:5028';

  private readonly TOKEN_KEY = 'accessToken';

  isLoggedIn = signal(this.hasToken());

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiBase}/login?useCookies=false`, request)
      .pipe(
        tap(response => {
          sessionStorage.setItem(this.TOKEN_KEY, response.accessToken);
          this.isLoggedIn.set(true);
        })
      );
  }

  register(user: RegisterRequest, password: string): Observable<unknown> {
    return this.http.post(
      `${this.apiBase}/api/auth/register?password=${encodeURIComponent(password)}`,
      user
    );
  }

  logout(): void {
    sessionStorage.removeItem(this.TOKEN_KEY);
    this.isLoggedIn.set(false);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return sessionStorage.getItem(this.TOKEN_KEY);
  }

  private hasToken(): boolean {
    return !!sessionStorage.getItem(this.TOKEN_KEY);
  }
}
