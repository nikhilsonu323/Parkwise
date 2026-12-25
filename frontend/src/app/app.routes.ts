import { Routes } from '@angular/router';
import { authGuard, guestGuard, mustChangePasswordGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: 'set-password',
    canActivate: [mustChangePasswordGuard],
    loadComponent: () => import('./features/auth/set-password/set-password.component').then((m) => m.SetPasswordComponent)
  },
  {
    path: 'reset-password',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/set-password/set-password.component').then((m) => m.SetPasswordComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/dashboard/dashboard-placeholder.component').then((m) => m.DashboardPlaceholderComponent)
  },
  { path: '**', redirectTo: 'login' }
];
