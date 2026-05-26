import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink,
            MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule],
  template: `
    <div class="auth-wrapper">
      <mat-card class="auth-card">

        <!-- Success state: email sent -->
        <div *ngIf="registered" class="success-state">
          <mat-icon class="big-icon">mark_email_unread</mat-icon>
          <h2>Check your inbox!</h2>
          <p>
            We sent a confirmation link to <strong>{{ registeredEmail }}</strong>.
            Click it to activate your account.
          </p>
          <p class="hint">
            Didn't receive it? Check your spam folder, or
            <a routerLink="/login">go to login</a> and request a new link.
          </p>
          <a mat-raised-button color="primary" routerLink="/dashboard" style="margin-top:16px;">
            Continue to app
          </a>
        </div>

        <!-- Registration form -->
        <ng-container *ngIf="!registered">
          <mat-card-header>
            <mat-card-title>
              <mat-icon color="primary">person_add</mat-icon>
              Create Account
            </mat-card-title>
            <mat-card-subtitle>Start tracking your friends' birthdays</mat-card-subtitle>
          </mat-card-header>

          <mat-card-content>
            <form [formGroup]="form" (ngSubmit)="onSubmit()">
              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Email</mat-label>
                <input matInput type="email" formControlName="email" autocomplete="email" />
                <mat-error *ngIf="form.get('email')?.invalid">Enter a valid email</mat-error>
              </mat-form-field>

              <mat-form-field appearance="outline" class="full-width">
                <mat-label>Password</mat-label>
                <input matInput [type]="showPassword ? 'text' : 'password'"
                       formControlName="password" autocomplete="new-password" />
                <button mat-icon-button matSuffix type="button" (click)="showPassword = !showPassword">
                  <mat-icon>{{ showPassword ? 'visibility_off' : 'visibility' }}</mat-icon>
                </button>
                <mat-error *ngIf="form.get('password')?.hasError('minlength')">Minimum 6 characters</mat-error>
                <mat-error *ngIf="form.get('password')?.hasError('required')">Password is required</mat-error>
              </mat-form-field>

              <p class="error-msg" *ngIf="errorMessage">{{ errorMessage }}</p>

              <button mat-raised-button color="primary" class="full-width" type="submit" [disabled]="loading">
                {{ loading ? 'Creating account...' : 'Register' }}
              </button>
            </form>
          </mat-card-content>

          <mat-card-actions>
            <p class="center">Already have an account? <a routerLink="/login">Sign in</a></p>
          </mat-card-actions>
        </ng-container>

      </mat-card>
    </div>
  `,
  styles: [`
    .auth-wrapper { display:flex; justify-content:center; align-items:center; min-height:80vh; }
    .auth-card { width:100%; max-width:400px; padding:16px; }
    .full-width { width:100%; margin-bottom:12px; display:block; }
    .error-msg { color:#e74c3c; font-size:14px; margin-bottom:8px; }
    .center { text-align:center; }
    mat-card-title { display:flex; align-items:center; gap:8px; }

    .success-state {
      display:flex; flex-direction:column; align-items:center;
      text-align:center; padding:24px 16px; gap:12px;
    }
    .big-icon { font-size:64px; height:64px; width:64px; color:#3498db; }
    .success-state h2 { margin:0; }
    .success-state p { margin:0; color:#555; }
    .hint { font-size:13px; color:#888; }
  `]
})
export class RegisterComponent {
  form: FormGroup;
  loading = false;
  showPassword = false;
  errorMessage = '';
  registered = false;
  registeredEmail = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.form = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMessage = '';

    this.authService.register(this.form.value).subscribe({
      next: () => {
        this.registeredEmail = this.form.value.email;
        this.registered = true;
        this.loading = false;
      },
      error: (err) => {
        if (err.error?.message) {
          this.errorMessage = err.error.message;
        } else if (err.error?.errors) {
          this.errorMessage = Array.isArray(err.error.errors)
            ? err.error.errors.join(' ')
            : Object.values(err.error.errors).flat().join(' ');
        } else if (err.status === 0) {
          this.errorMessage = 'Cannot reach the server. Make sure the API is running on port 5000.';
        } else {
          this.errorMessage = `Error ${err.status}: Registration failed. Please try again.`;
        }
        this.loading = false;
      }
    });
  }
}
