import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { AuthResponse, AuthenticatedUser, LoginRequest, RegisterRequest } from '../models/auth';
import { ApiService } from './api';

const storageKey = 'ecommerce.auth';

interface StoredAuthentication {
  accessToken: string;
  expiresAtUtc: string;
  user: AuthenticatedUser;
}

function isStoredAuthentication(value: unknown): value is StoredAuthentication {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const candidate = value as Record<string, unknown>;
  if (
    typeof candidate['accessToken'] !== 'string'
    || typeof candidate['expiresAtUtc'] !== 'string'
    || typeof candidate['user'] !== 'object'
    || candidate['user'] === null
  ) {
    return false;
  }

  const user = candidate['user'] as Record<string, unknown>;
  return Number.isInteger(user['userId'])
    && typeof user['name'] === 'string'
    && typeof user['email'] === 'string'
    && typeof user['role'] === 'string';
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);
  private readonly tokenSignal = signal<string | null>(null);
  readonly user = signal<AuthenticatedUser | null>(null);
  private expiresAt = 0;

  constructor() {
    this.restoreSession();
  }

  token(): string | null {
    if (!this.tokenSignal() || this.expiresAt <= Date.now()) {
      if (this.tokenSignal()) {
        this.logout();
      }
      return null;
    }

    return this.tokenSignal();
  }

  isAuthenticated(): boolean {
    return this.token() !== null;
  }

  hasRole(role: string): boolean {
    return this.isAuthenticated() && this.user()?.role === role;
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(this.api.endpoint('auth/login'), request)
      .pipe(tap((response) => this.accept(response)));
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(this.api.endpoint('auth/register'), request)
      .pipe(tap((response) => this.accept(response)));
  }

  logout(): void {
    sessionStorage.removeItem(storageKey);
    this.tokenSignal.set(null);
    this.user.set(null);
    this.expiresAt = 0;
  }

  private accept(response: AuthResponse): void {
    const expiresAt = Date.parse(response.expiresAtUtc);
    if (
      typeof response.accessToken !== 'string'
      || !response.accessToken
      || !Number.isFinite(expiresAt)
      || expiresAt <= Date.now()
      || !isStoredAuthentication({
        accessToken: response.accessToken,
        expiresAtUtc: response.expiresAtUtc,
        user: response.user,
      })
    ) {
      throw new Error('The authentication response is invalid or expired.');
    }

    const stored: StoredAuthentication = {
      accessToken: response.accessToken,
      expiresAtUtc: response.expiresAtUtc,
      user: response.user,
    };
    sessionStorage.setItem(storageKey, JSON.stringify(stored));
    this.expiresAt = expiresAt;
    this.tokenSignal.set(response.accessToken);
    this.user.set(response.user);
  }

  private restoreSession(): void {
    const raw = sessionStorage.getItem(storageKey);
    if (!raw) {
      return;
    }

    try {
      const parsed: unknown = JSON.parse(raw);
      if (!isStoredAuthentication(parsed)) {
        this.logout();
        return;
      }

      const stored = parsed;
      const expiresAt = Date.parse(stored.expiresAtUtc);
      if (
        !stored.accessToken
        || !Number.isFinite(expiresAt)
        || expiresAt <= Date.now()
      ) {
        this.logout();
        return;
      }

      this.expiresAt = expiresAt;
      this.tokenSignal.set(stored.accessToken);
      this.user.set(stored.user);
    } catch (error: unknown) {
      this.logout();
      console.error('Could not restore the saved authentication session.', error);
    }
  }
}
