import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { FriendsService } from '../../services/friends.service';
import { Friend } from '../../models/friend.model';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, MatCardModule, MatButtonModule, MatIconModule, MatChipsModule, MatProgressSpinnerModule],
  templateUrl: './dashboard.component.html',
  styles: [`
    h1 { margin-bottom:24px; }
    h2 { display:flex; align-items:center; gap:8px; margin-bottom:16px; }
    .cards-grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(260px,1fr)); gap:16px; }
    .birthday-card { border-left:4px solid #e74c3c; }
    .friend-card { border-left:4px solid #3498db; }
    .empty-card mat-card-content { display:flex; flex-direction:column; align-items:center; padding:32px; color:#888; }
    .empty-card mat-icon { font-size:48px; height:48px; width:48px; }
    .section-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:16px; }
    .spinner-wrapper { display:flex; justify-content:center; padding:48px; }
    mat-chip { margin-left:8px; font-size:12px; }
  `]
})
export class DashboardComponent implements OnInit {
  friends: Friend[] = [];
  upcoming: Friend[] = [];
  loading = true;
  email = '';

  constructor(private friendsService: FriendsService, private authService: AuthService) {}

  ngOnInit(): void {
    this.email = this.authService.getEmail() || '';
    this.friendsService.getAll().subscribe({
      next: (friends) => {
        this.friends = friends.sort((a, b) => a.daysUntilBirthday - b.daysUntilBirthday);
        this.upcoming = friends.filter(f => f.daysUntilBirthday <= 7);
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
