import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthService } from './auth';
import { roleGuard } from './auth-guards';

@Component({ standalone: true, template: '' })
class GuardTestPage {}

describe('roleGuard', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([
          {
            path: 'orders/:id',
            component: GuardTestPage,
            canActivate: [roleGuard],
            data: { roles: ['Customer'] },
          },
          { path: 'login', component: GuardTestPage },
        ]),
        { provide: AuthService, useValue: { isAuthenticated: vi.fn(() => false) } },
      ],
    });
  });

  it('preserves the protected route when redirecting to sign in', async () => {
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/orders/42');

    expect(router.url).toBe('/login?returnUrl=%2Forders%2F42');
  });
});
