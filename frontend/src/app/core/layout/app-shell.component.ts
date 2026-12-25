import { Component, computed, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import {
  ArrowUpRight,
  BarChart3,
  ChevronRight,
  LayoutDashboard,
  ListChecks,
  LogOut,
  LucideAngularModule,
  Plus,
  Settings,
  Truck,
  Users,
  X
} from 'lucide-angular';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LucideAngularModule],
  templateUrl: './app-shell.component.html'
})
export class AppShellComponent {
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly menuOpen = signal(false);
  readonly currentUrl = signal(this.router.url);

  readonly logoutIcon = LogOut;
  readonly closeIcon = X;
  readonly chevronRightIcon = ChevronRight;

  constructor() {
    this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe((e) => this.currentUrl.set(e.urlAfterRedirects));
  }

  readonly initials = computed(() => {
    const name = this.auth.user()?.fullName?.trim() || 'PK';
    const parts = name.split(/\s+/);
    return parts.length >= 2
      ? `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      : name.slice(0, 2).toUpperCase();
  });

  readonly currentTitle = computed(() => {
    const url = this.currentUrl();
    if (url.includes('/entry')) return 'Vehicle entry';
    if (url.includes('/exit')) return 'Vehicle exit';
    if (url.includes('/parked')) return 'Currently parked';
    if (url.includes('/receipt')) return 'Receipt';
    if (url.includes('/billing')) return 'Billing configuration';
    if (url.includes('/vehicle-types')) return 'Vehicle types';
    if (url.includes('/employees')) return 'Employees';
    if (url.includes('/history')) return 'Parking history';
    if (url.includes('/analytics')) return 'Reports & analytics';
    return 'Dashboard';
  });

  readonly navItems = computed(() => {
    const items = [];
    if (this.auth.hasPrivilege('dashboard.view')) {
      items.push({ label: 'Dashboard', route: '/dashboard', icon: LayoutDashboard });
    }
    if (this.auth.hasPrivilege('entry.create')) {
      items.push({ label: 'Vehicle entry', route: '/entry', icon: Plus });
    }
    if (this.auth.hasPrivilege('exit.process')) {
      items.push({ label: 'Vehicle exit', route: '/exit', icon: ArrowUpRight });
    }
    if (this.auth.hasPrivilege('parked.view')) {
      items.push({ label: 'Currently parked', route: '/parked', icon: ListChecks });
    }
    if (this.auth.hasPrivilege('history.view')) {
      items.push({ label: 'Parking history', route: '/history', icon: ListChecks });
    }
    if (this.auth.hasPrivilege('analytics.view')) {
      items.push({ label: 'Analytics', route: '/analytics', icon: BarChart3 });
    }
    if (this.auth.hasPrivilege('billing.manage')) {
      items.push({ label: 'Billing settings', route: '/billing', icon: Settings });
    }
    if (this.auth.hasPrivilege('vehicle_types.manage')) {
      items.push({ label: 'Vehicle types', route: '/vehicle-types', icon: Truck });
    }
    if (this.auth.hasPrivilege('employees.manage')) {
      items.push({ label: 'Employees', route: '/employees', icon: Users });
    }
    return items;
  });

  readonly mobileTabs = computed(() => {
    const tabs = [];
    if (this.auth.hasPrivilege('dashboard.view')) {
      tabs.push({ label: 'Home', route: '/dashboard', icon: LayoutDashboard });
    }
    if (this.auth.hasPrivilege('entry.create')) {
      tabs.push({ label: 'Entry', route: '/entry', icon: Plus });
    }
    if (this.auth.hasPrivilege('exit.process')) {
      tabs.push({ label: 'Exit', route: '/exit', icon: ArrowUpRight });
    }
    if (this.auth.hasPrivilege('parked.view')) {
      tabs.push({ label: 'Parked', route: '/parked', icon: ListChecks });
    }
    return tabs;
  });

  readonly settingsItems = computed(() => {
    const items: { label: string; hint: string; route: string | null; icon: typeof Settings }[] = [];
    if (this.auth.hasPrivilege('analytics.view')) {
      items.push({ label: 'Revenue analytics', hint: 'Daily & monthly collections', route: '/analytics', icon: BarChart3 });
    }
    if (this.auth.hasPrivilege('history.view')) {
      items.push({ label: 'Parking history', hint: 'Completed sessions & receipts', route: '/history', icon: ListChecks });
    }
    if (this.auth.hasPrivilege('billing.manage')) {
      items.push({ label: 'Billing configuration', hint: 'Rates, intervals & rounding', route: '/billing', icon: Settings });
    }
    if (this.auth.hasPrivilege('vehicle_types.manage')) {
      items.push({ label: 'Vehicle types & icons', hint: 'Dynamic vehicle categories', route: '/vehicle-types', icon: Truck });
    }
    if (this.auth.hasPrivilege('employees.manage')) {
      items.push({ label: 'Employee management', hint: 'Staff accounts & roles', route: '/employees', icon: Users });
    }
    return items;
  });
}
