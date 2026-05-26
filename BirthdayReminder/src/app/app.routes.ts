import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'confirm-email',
    loadComponent: () => import('./pages/confirm-email/confirm-email.component').then(m => m.ConfirmEmailComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'friends',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/friends/friends-list.component').then(m => m.FriendsListComponent)
  },
  {
    path: 'friends/new',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/friends/friend-form.component').then(m => m.FriendFormComponent)
  },
  {
    path: 'friends/:id/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/friends/friend-form.component').then(m => m.FriendFormComponent)
  },
  { path: '**', redirectTo: 'dashboard' }
];
