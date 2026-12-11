import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { ApiService } from './api';
import { AuthService } from './auth';
import { authInterceptor } from './auth-interceptor';

describe('AuthService and authInterceptor', () => {
  let auth: AuthService;
  let api: ApiService;
  let client: HttpClient;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    auth = TestBed.inject(AuthService);
    api = TestBed.inject(ApiService);
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    sessionStorage.clear();
  });

  it('saves login data and attaches the bearer token to subsequent API requests', () => {
    const expiresAtUtc = new Date(Date.now() + 60_000).toISOString();
    auth.login({ email: 'customer@example.com', password: 'secure-password' }).subscribe();
    const login = http.expectOne('http://localhost:5123/api/auth/login');
    expect(login.request.method).toBe('POST');
    expect(login.request.body).toEqual({ email: 'customer@example.com', password: 'secure-password' });
    login.flush({
      accessToken: 'test-access-token',
      expiresAtUtc,
      user: { userId: 3, name: 'Customer', email: 'customer@example.com', role: 'Customer' },
    });

    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.hasRole('Customer')).toBe(true);
    expect(JSON.parse(sessionStorage.getItem('ecommerce.auth') ?? '{}').accessToken)
      .toBe('test-access-token');

    api.getHealth().subscribe();
    const health = http.expectOne('http://localhost:5123/api/health');
    expect(health.request.headers.get('Authorization')).toBe('Bearer test-access-token');
    health.flush({ status: 'Running', database: 'Connected' });
  });

  it('removes the saved session and omits authorization after logout', () => {
    auth.logout();
    expect(auth.isAuthenticated()).toBe(false);
    expect(sessionStorage.getItem('ecommerce.auth')).toBeNull();

    api.getHealth().subscribe();
    const health = http.expectOne('http://localhost:5123/api/health');
    expect(health.request.headers.has('Authorization')).toBe(false);
    health.flush({ status: 'Running', database: 'Connected' });
  });

  it('does not send the bearer token to a non-API URL', () => {
    const expiresAtUtc = new Date(Date.now() + 60_000).toISOString();
    auth.login({ email: 'customer@example.com', password: 'secure-password' }).subscribe();
    http.expectOne('http://localhost:5123/api/auth/login').flush({
      accessToken: 'test-access-token',
      expiresAtUtc,
      user: { userId: 3, name: 'Customer', email: 'customer@example.com', role: 'Customer' },
    });

    client.get('https://example.test/resource').subscribe();
    const external = http.expectOne('https://example.test/resource');
    expect(external.request.headers.has('Authorization')).toBe(false);
    external.flush({});
  });
});
