import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ArrowUpRight, LucideAngularModule, Plus } from 'lucide-angular';
import { DashboardSummary } from '../../core/models/parking.models';
import { AuthService } from '../../core/services/auth.service';
import { ParkingService } from '../../core/services/parking.service';
import { VehicleIconComponent } from '../../shared/vehicle-icon.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, DatePipe, DecimalPipe, LucideAngularModule, VehicleIconComponent],
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly parking = inject(ParkingService);

  readonly plusIcon = Plus;
  readonly exitIcon = ArrowUpRight;

  readonly loading = signal(true);
  readonly summary = signal<DashboardSummary | null>(null);

  ngOnInit(): void {
    this.parking.getDashboard().subscribe({
      next: (res) => {
        this.summary.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
