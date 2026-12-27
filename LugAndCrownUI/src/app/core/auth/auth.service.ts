import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  email: string;
  role: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiBase = 'https://localhost:7086/api/auth';

  readonly accessToken = signal<string | null>(null);
  readonly userEmail = signal<string | null>(null);
  readonly role = signal<string | null>(null);

  loginWithGoogle(idToken: string) {
    return this.http.post<AuthResponse>(`${this.apiBase}/google`, { idToken }).pipe(
      tap((res) => this.setSession(res))
    );
  }

  refreshSession() {
    const refreshToken = sessionStorage.getItem('lc_rt');
    return this.http.post<AuthResponse>(`${this.apiBase}/refresh`, { refreshToken }).pipe(
      tap((res) => this.setSession(res))
    );
  }

  logout() {
    sessionStorage.removeItem('lc_rt');
    this.accessToken.set(null);
    this.userEmail.set(null);
    this.role.set(null);
  }

  private setSession(res: AuthResponse) {
    this.accessToken.set(res.accessToken);
    this.userEmail.set(res.email);
    this.role.set(res.role);
    sessionStorage.setItem('lc_rt', res.refreshToken);
  }
}