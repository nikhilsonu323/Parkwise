import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { VehicleType } from '../../../core/models/parking.models';
import { AdminService } from '../../../core/services/admin.service';
import { ParkingService } from '../../../core/services/parking.service';
import { VehicleIconComponent } from '../../../shared/vehicle-icon.component';

@Component({
  selector: 'app-vehicle-types',
  standalone: true,
  imports: [ReactiveFormsModule, VehicleIconComponent],
  templateUrl: './vehicle-types.component.html'
})
export class VehicleTypesComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly parking = inject(ParkingService);
  private readonly admin = inject(AdminService);

  readonly iconOptions = [
    { key: 'directions_bus', label: 'Bus' },
    { key: 'bus_front', label: 'Mini-Bus' },
    { key: 'local_shipping', label: 'Lorry' },
    { key: 'container', label: 'Container' },
    { key: 'two_wheeler', label: 'Bike' },
    { key: 'agriculture', label: 'Tractor' },
    { key: 'caravan', label: 'Trailer' },
    { key: 'forklift', label: 'Loader' },
    { key: 'taxi', label: 'Auto/Cab' },
    { key: 'directions_car', label: 'Car/Other' }
  ];

  readonly types = signal<VehicleType[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    iconKey: ['directions_bus', Validators.required],
    sortOrder: [4, Validators.required],
    isActive: [true]
  });

  ngOnInit(): void {
    this.loadTypes();
  }

  startEdit(vt: VehicleType): void {
    this.editingId.set(vt.id);
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.form.setValue({
      name: vt.name,
      iconKey: vt.iconKey,
      sortOrder: vt.sortOrder,
      isActive: vt.isActive
    });
  }

  resetForm(): void {
    this.editingId.set(null);
    this.form.setValue({
      name: '',
      iconKey: 'directions_bus',
      sortOrder: this.types().length + 1,
      isActive: true
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.errorMessage.set('Please enter a vehicle type name.');
      return;
    }

    this.saving.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const payload = this.form.getRawValue();
    const id = this.editingId();
    const req$ = id ? this.admin.updateVehicleType(id, payload) : this.admin.createVehicleType(payload);

    req$.subscribe({
      next: () => {
        this.saving.set(false);
        this.successMessage.set(id ? 'Vehicle type updated.' : 'Vehicle type added.');
        this.loadTypes();
        this.resetForm();
      },
      error: (err) => {
        this.saving.set(false);
        this.errorMessage.set(err?.error?.message ?? 'Unable to save vehicle type.');
      }
    });
  }

  private loadTypes(): void {
    this.loading.set(true);
    this.parking.getVehicleTypes(false).subscribe({
      next: (list) => {
        this.types.set(list);
        this.loading.set(false);
        if (!this.editingId()) {
          this.form.controls.sortOrder.setValue(list.length + 1);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
