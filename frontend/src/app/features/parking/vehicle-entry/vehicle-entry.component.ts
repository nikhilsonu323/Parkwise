import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ArrowRight, LucideAngularModule } from 'lucide-angular';
import { ParkingSession, VehicleType } from '../../../core/models/parking.models';
import { ParkingService } from '../../../core/services/parking.service';
import { VehicleIconComponent } from '../../../shared/vehicle-icon.component';

@Component({
  selector: 'app-vehicle-entry',
  standalone: true,
  imports: [ReactiveFormsModule, LucideAngularModule, VehicleIconComponent],
  templateUrl: './vehicle-entry.component.html'
})
export class VehicleEntryComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly parking = inject(ParkingService);
  private readonly router = inject(Router);

  readonly arrowRightIcon = ArrowRight;

  readonly vehicleTypes = signal<VehicleType[]>([]);
  readonly submitting = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly duplicateSession = signal<ParkingSession | null>(null);

  readonly form = this.fb.nonNullable.group({
    registrationNumber: ['', [Validators.required, Validators.minLength(4)]],
    vehicleTypeId: ['', Validators.required],
    remarks: ['']
  });

  ngOnInit(): void {
    this.parking.getVehicleTypes(true).subscribe({
      next: (types) => {
        this.vehicleTypes.set(types);
        if (types.length > 0 && !this.form.controls.vehicleTypeId.value) {
          this.form.controls.vehicleTypeId.setValue(types[0].id);
        }
      },
      error: () => this.errorMessage.set('Could not load vehicle types.')
    });
  }

  selectVehicleType(id: string): void {
    this.form.controls.vehicleTypeId.setValue(id);
  }

  submit(): void {
    if (this.form.invalid) {
      this.errorMessage.set('Please enter a valid vehicle number and select a vehicle type.');
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);

    const raw = this.form.getRawValue();
    this.parking
      .registerEntry({
        registrationNumber: raw.registrationNumber,
        vehicleTypeId: raw.vehicleTypeId,
        remarks: raw.remarks || null
      })
      .subscribe({
        next: (session) => {
          this.submitting.set(false);
          void this.router.navigate(['/receipt', session.id]);
        },
        error: (err) => {
          this.submitting.set(false);
          if (err?.status === 409 && err?.error?.activeSession) {
            this.duplicateSession.set(err.error.activeSession as ParkingSession);
            return;
          }
          this.errorMessage.set(err?.error?.message ?? 'Unable to register vehicle entry.');
        }
      });
  }

  openActiveForExit(session: ParkingSession): void {
    this.duplicateSession.set(null);
    void this.router.navigate(['/exit'], { queryParams: { query: session.receiptNumber } });
  }
}
