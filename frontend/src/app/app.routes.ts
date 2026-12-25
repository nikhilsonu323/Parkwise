import { Routes } from '@angular/router';
import { authGuard, guestGuard, mustChangePasswordGuard, privilegeGuard } from './core/guards/auth.guard';
import { AppShellComponent } from './core/layout/app-shell.component';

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
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        canActivate: [privilegeGuard('dashboard.view')],
        loadComponent: () => import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent)
      },
      {
        path: 'entry',
        canActivate: [privilegeGuard('entry.create')],
        loadComponent: () =>
          import('./features/parking/vehicle-entry/vehicle-entry.component').then((m) => m.VehicleEntryComponent)
      },
      {
        path: 'parked',
        canActivate: [privilegeGuard('parked.view')],
        loadComponent: () =>
          import('./features/parking/currently-parked/currently-parked.component').then(
            (m) => m.CurrentlyParkedComponent
          )
      },
      {
        path: 'exit',
        canActivate: [privilegeGuard('exit.process')],
        loadComponent: () =>
          import('./features/parking/vehicle-exit/vehicle-exit.component').then((m) => m.VehicleExitComponent)
      },
      {
        path: 'receipt/:id',
        loadComponent: () =>
          import('./features/parking/receipt/receipt.component').then((m) => m.ReceiptComponent)
      },
      {
        path: 'billing',
        canActivate: [privilegeGuard('billing.manage')],
        loadComponent: () =>
          import('./features/admin/billing-config/billing-config.component').then((m) => m.BillingConfigComponent)
      },
      {
        path: 'vehicle-types',
        canActivate: [privilegeGuard('vehicle_types.manage')],
        loadComponent: () =>
          import('./features/admin/vehicle-types/vehicle-types.component').then((m) => m.VehicleTypesComponent)
      },
      {
        path: 'employees',
        canActivate: [privilegeGuard('employees.manage')],
        loadComponent: () =>
          import('./features/admin/employees/employees.component').then((m) => m.EmployeesComponent)
      },
      {
        path: 'history',
        canActivate: [privilegeGuard('history.view')],
        loadComponent: () =>
          import('./features/reports/parking-history/parking-history.component').then(
            (m) => m.ParkingHistoryComponent
          )
      },
      {
        path: 'analytics',
        canActivate: [privilegeGuard('analytics.view')],
        loadComponent: () =>
          import('./features/reports/revenue-analytics/revenue-analytics.component').then(
            (m) => m.RevenueAnalyticsComponent
          )
      }
    ]
  },
  { path: '**', redirectTo: 'login' }
];
