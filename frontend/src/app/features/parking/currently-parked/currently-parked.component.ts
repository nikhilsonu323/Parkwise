import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { LucideAngularModule, Search } from 'lucide-angular';
import { ParkingSession, VehicleType } from '../../../core/models/parking.models';
import { ParkingService } from '../../../core/services/parking.service';
import { VehicleIconComponent } from '../../../shared/vehicle-icon.component';

@Component({
  selector: 'app-currently-parked',
  standalone: true,
  imports: [DatePipe, LucideAngularModule, VehicleIconComponent],
  templateUrl: './currently-parked.component.html'
})
export class CurrentlyParkedComponent implements OnInit {
  private readonly parking = inject(ParkingService);
  private readonly router = inject(Router);

  readonly searchIcon = Search;

  readonly vehicleTypes = signal<VehicleType[]>([]);
  readonly sessions = signal<ParkingSession[]>([]);
  readonly search = signal('');
  readonly selectedTypeId = signal<string | null>(null);
  readonly loading = signal(true);

  ngOnInit(): void {
    this.parking.getVehicleTypes(true).subscribe({
      next: (types) => this.vehicleTypes.set(types)
    });
    this.loadSessions();
  }

  onSearchChange(event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.search.set(val);
    this.loadSessions();
  }

  selectType(typeId: string | null): void {
    this.selectedTypeId.set(typeId);
    this.loadSessions();
  }

  goToExit(session: ParkingSession): void {
    void this.router.navigate(['/exit'], { queryParams: { query: session.receiptNumber } });
  }

  private loadSessions(): void {
    this.loading.set(true);
    this.parking.getActiveSessions(this.search(), this.selectedTypeId()).subscribe({
      next: (list) => {
        this.sessions.set(list);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
