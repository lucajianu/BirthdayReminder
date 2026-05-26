import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { FriendsService } from '../../services/friends.service';
import { Friend } from '../../models/friend.model';

@Component({
  selector: 'app-friends-list',
  standalone: true,
  imports: [CommonModule, RouterLink, MatTableModule, MatButtonModule, MatIconModule, MatCardModule, MatProgressSpinnerModule, MatDialogModule, MatSnackBarModule],
  template: `
    <div class="page-header">
      <h1>Friends</h1>
      <a mat-raised-button color="primary" routerLink="/friends/new">
        <mat-icon>person_add</mat-icon> Add Friend
      </a>
    </div>

    <div *ngIf="loading" class="spinner-wrapper">
      <mat-spinner diameter="48"></mat-spinner>
    </div>

    <mat-card *ngIf="!loading">
      <table mat-table [dataSource]="friends" class="full-width">
        <ng-container matColumnDef="name">
          <th mat-header-cell *matHeaderCellDef>Name</th>
          <td mat-cell *matCellDef="let f">{{ f.name }}</td>
        </ng-container>

        <ng-container matColumnDef="birthDate">
          <th mat-header-cell *matHeaderCellDef>Birthday</th>
          <td mat-cell *matCellDef="let f">{{ f.birthDate | date:'MMM d, yyyy' }}</td>
        </ng-container>

        <ng-container matColumnDef="daysUntil">
          <th mat-header-cell *matHeaderCellDef>Days Until</th>
          <td mat-cell *matCellDef="let f">
            <span [class.soon]="f.daysUntilBirthday <= 7">
              {{ f.daysUntilBirthday === 0 ? 'Today!' : f.daysUntilBirthday + ' days' }}
            </span>
          </td>
        </ng-container>

        <ng-container matColumnDef="moneyTheyGaveMe">
          <th mat-header-cell *matHeaderCellDef>They Gave Me</th>
          <td mat-cell *matCellDef="let f">{{ f.totalTheyGaveMe | currency }}</td>
        </ng-container>

        <ng-container matColumnDef="moneyIGaveThem">
          <th mat-header-cell *matHeaderCellDef>I Gave Them</th>
          <td mat-cell *matCellDef="let f">{{ f.totalIGaveThem | currency }}</td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef></th>
          <td mat-cell *matCellDef="let f">
            <a mat-icon-button color="primary" [routerLink]="['/friends', f.id, 'edit']" title="Edit">
              <mat-icon>edit</mat-icon>
            </a>
            <button mat-icon-button color="warn" (click)="confirmDelete(f)" title="Delete">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns;" [class.highlighted]="row.daysUntilBirthday <= 7"></tr>
      </table>

      <p *ngIf="friends.length === 0" class="empty">
        No friends yet. <a routerLink="/friends/new">Add your first one!</a>
      </p>
    </mat-card>
  `,
  styles: [`
    .page-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:24px; }
    .full-width { width:100%; }
    .soon { color:#e74c3c; font-weight:600; }
    .highlighted { background:#fff3f3; }
    .empty { padding:24px; text-align:center; color:#888; }
    .spinner-wrapper { display:flex; justify-content:center; padding:48px; }
    td, th { padding: 12px 16px !important; }
  `]
})
export class FriendsListComponent implements OnInit {
  friends: Friend[] = [];
  loading = true;
  displayedColumns = ['name', 'birthDate', 'daysUntil', 'moneyTheyGaveMe', 'moneyIGaveThem', 'actions'];

  constructor(
    private friendsService: FriendsService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadFriends();
  }

  loadFriends(): void {
    this.loading = true;
    this.friendsService.getAll().subscribe({
      next: (friends) => {
        this.friends = friends.sort((a, b) => a.daysUntilBirthday - b.daysUntilBirthday);
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  confirmDelete(friend: Friend): void {
    if (!confirm(`Delete ${friend.name}? This cannot be undone.`)) return;
    this.friendsService.delete(friend.id).subscribe({
      next: () => {
        this.snackBar.open(`${friend.name} deleted.`, 'OK', { duration: 3000 });
        this.loadFriends();
      },
      error: () => this.snackBar.open('Failed to delete. Please try again.', 'OK', { duration: 3000 })
    });
  }
}
