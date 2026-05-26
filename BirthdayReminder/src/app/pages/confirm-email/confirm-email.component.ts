import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-confirm-email',
  standalone: true,
  imports: [CommonModule, RouterLink, MatCardModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  template: `
    <div class="wrapper">
      <mat-card class="card">

        <div *ngIf="status === 'loading'" class="center">
          <mat-spinner diameter="48"></mat-spinner>
          <p>Confirming your email...</p>
        </div>

        <div *ngIf="status === 'success'" class="center">
          <mat-icon class="big-icon success-icon">check_circle</mat-icon>
          <h2>Email Confirmed!</h2>
          <p>Your account is now verified. You can log in and start using Birthday Reminder.</p>
          <a mat-raised-button color="primary" routerLink="/login">Go to Login</a>
        </div>

        <div *ngIf="status === 'already'" class="center">
          <mat-icon class="big-icon info-icon">verified</mat-icon>
          <h2>Already Confirmed</h2>
          <p>This email address has already been verified.</p>
          <a mat-raised-button color="primary" routerLink="/login">Go to Login</a>
        </div>

        <div *ngIf="status === 'error'" class="center">
          <mat-icon class="big-icon error-icon">error_outline</mat-icon>
          <h2>Confirmation Failed</h2>
          <p>{{ errorMessage }}</p>
          <p style="font-size:13px;color:#888;">
            If your link expired, you can request a new one from the login page.
          </p>
          <a mat-raised-button routerLink="/login">Back to Login</a>
        </div>

      </mat-card>
    </div>
  `,
  styles: [`
    .wrapper { display:flex; justify-content:center; align-items:center; min-height:80vh; }
    .card { width:100%; max-width:440px; padding:32px 24px; }
    .center { display:flex; flex-direction:column; align-items:center; text-align:center; gap:12px; }
    .big-icon { font-size:64px; height:64px; width:64px; }
    .success-icon { color:#2ecc71; }
    .info-icon { color:#3498db; }
    .error-icon { color:#e74c3c; }
    h2 { margin:0; }
    p { margin:0; color:#555; }
  `]
})
export class ConfirmEmailComponent implements OnInit {
  status: 'loading' | 'success' | 'already' | 'error' = 'loading';
  errorMessage = 'The confirmation link is invalid or has expired.';

  constructor(private route: ActivatedRoute, private http: HttpClient) {}

  ngOnInit(): void {
    const userId = this.route.snapshot.queryParamMap.get('userId');
    const token  = this.route.snapshot.queryParamMap.get('token');

    if (!userId || !token) {
      this.status = 'error';
      return;
    }

    this.http.get<{ message: string }>(
      `${environment.apiUrl}/auth/confirm-email?userId=${encodeURIComponent(userId)}&token=${encodeURIComponent(token)}`
    ).subscribe({
      next: (res) => {
        this.status = res.message.includes('already') ? 'already' : 'success';
      },
      error: (err) => {
        this.status = 'error';
        this.errorMessage = err.error?.message ?? 'The confirmation link is invalid or has expired.';
      }
    });
  }
}
