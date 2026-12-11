import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth';
import { getApiErrorMessage } from '../../core/services/api-error';

@Component({
  selector: 'app-auth-page',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <section class="store-page auth-page">
      <div class="auth-card">
        <p class="eyebrow">{{ registering ? 'Join our store' : 'Welcome back' }}</p>
        <h1>{{ registering ? 'Create your account' : 'Sign in' }}</h1>
        <p class="muted">
          {{ registering ? 'Create a customer account to manage your cart and orders.' : 'Sign in to continue shopping.' }}
        </p>
        @if (error(); as message) {
          <p class="notice error" role="alert">{{ message }}</p>
        }
        <form [formGroup]="form" (ngSubmit)="submit()" novalidate>
          @if (registering) {
            <label for="auth-name">Name</label>
            <input id="auth-name" type="text" formControlName="name" maxlength="100" autocomplete="name" />
            @if (form.controls.name.touched && form.controls.name.invalid) {
              <p class="field-error">Enter your name (up to 100 characters).</p>
            }
          }
          <label for="auth-email">Email</label>
          <input id="auth-email" type="email" formControlName="email" maxlength="254" autocomplete="email" />
          @if (form.controls.email.touched && form.controls.email.invalid) {
            <p class="field-error">Enter a valid email address.</p>
          }
          <label for="auth-password">Password</label>
          <input
            id="auth-password"
            type="password"
            formControlName="password"
            minlength="8"
            maxlength="128"
            [autocomplete]="registering ? 'new-password' : 'current-password'"
          />
          @if (form.controls.password.touched && form.controls.password.invalid) {
            <p class="field-error">Password must be between 8 and 128 characters.</p>
          }
          <button class="button primary" type="submit" [disabled]="saving()">
            {{ saving() ? 'Please wait…' : registering ? 'Create account' : 'Sign in' }}
          </button>
        </form>
        <p class="auth-switch">
          {{ registering ? 'Already have an account?' : 'New to the store?' }}
          <a [routerLink]="registering ? '/login' : '/register'">
            {{ registering ? 'Sign in' : 'Create an account' }}
          </a>
        </p>
      </div>
    </section>
  `,
})
export class AuthPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);

  readonly registering = this.route.snapshot.data['mode'] === 'register';
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email, Validators.maxLength(254)],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(8), Validators.maxLength(128)],
    }),
  });

  ngOnInit(): void {
    if (!this.registering) {
      this.form.controls.name.clearValidators();
      this.form.controls.name.updateValueAndValidity();
    }
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.error.set(null);
    const value = this.form.getRawValue();
    const request = this.registering
      ? this.auth.register({
          name: value.name.trim(),
          email: value.email.trim(),
          password: value.password,
        })
      : this.auth.login({
          email: value.email.trim(),
          password: value.password,
        });

    request.subscribe({
      next: (response) => {
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const defaultUrl = response.user.role === 'Admin' ? '/admin' : '/';
        const destination = returnUrl?.startsWith('/')
          && !returnUrl.startsWith('//')
          && !returnUrl.includes('\\')
          ? returnUrl
          : defaultUrl;
        void this.router.navigateByUrl(destination);
      },
      error: (error: unknown) => {
        this.error.set(getApiErrorMessage(error, 'Could not authenticate. Please try again.'));
        this.saving.set(false);
      },
    });
  }
}
