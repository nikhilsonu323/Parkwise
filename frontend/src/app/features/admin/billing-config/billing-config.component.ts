import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { BillingConfig, RoundingMode } from '../../../core/models/admin.models';
import { VehicleType } from '../../../core/models/parking.models';
import { AdminService } from '../../../core/services/admin.service';
import { ParkingService } from '../../../core/services/parking.service';
import { AppSelectComponent, SelectOption } from '../../../shared/app-select.component';

@Component({
  selector: 'app-billing-config',
  standalone: true,
  imports: [ReactiveFormsModule, AppSelectComponent],
  templateUrl: './billing-config.component.html'
})
export class BillingConfigComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly admin = inject(AdminService);
  private readonly parking = inject(ParkingService);

  readonly durationRoundingOptions: SelectOption<RoundingMode>[] = [
    { label: 'Round up (Ceiling)', value: 1 },
    { label: 'Round down (Floor)', value: 2 },
    { label: 'Nearest', value: 3 },
    { label: 'Exact (No rounding)', value: 4 }
  ];

  readonly amountRoundingOptions: SelectOption<RoundingMode>[] = [
    { label: 'Exact', value: 4 },
    { label: 'Round up (Ceiling)', value: 1 },
    { label: 'Round down (Floor)', value: 2 },
    { label: 'Nearest', value: 3 }
  ];

  readonly configs = signal<BillingConfig[]>([]);
  readonly vehicleTypes = signal<VehicleType[]>([]);
  readonly scopeOptions = computed<SelectOption<string>[]>(() => [
    { label: 'Global default', value: '' },
    ...this.vehicleTypes().map((vt) => ({ label: vt.name, value: vt.id }))
  ]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    vehicleTypeId: [''],
    rateAmount: [100, [Validators.required, Validators.min(0)]],
    intervalMinutes: [1440, [Validators.required, Validators.min(1)]],
    durationRoundingMode: [1 as RoundingMode],
    roundDurationToMinutes: [1440, [Validators.required, Validators.min(1)]],
    amountRoundingMode: [4 as RoundingMode],
    roundAmountTo: [1, [Validators.required, Validators.min(1)]],
    graceMinutes: [0, [Validators.required, Validators.min(0)]]
  });

  ngOnInit(): void {
    this.parking.getVehicleTypes(true).subscribe({
      next: (list) => this.vehicleTypes.set(list)
    });
    this.loadConfigs();
  }

  loadIntoForm(cfg: BillingConfig): void {
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.form.setValue({
      vehicleTypeId: cfg.vehicleTypeId ?? '',
      rateAmount: cfg.rateAmount,
      intervalMinutes: cfg.intervalMinutes,
      durationRoundingMode: cfg.durationRoundingMode,
      roundDurationToMinutes: cfg.roundDurationToMinutes,
      amountRoundingMode: cfg.amountRoundingMode,
      roundAmountTo: cfg.roundAmountTo,
      graceMinutes: cfg.graceMinutes
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.errorMessage.set('Please check all numeric fields.');
      return;
    }

    this.saving.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const raw = this.form.getRawValue();
    this.admin
      .saveBillingConfig({
        vehicleTypeId: raw.vehicleTypeId ? raw.vehicleTypeId : null,
        rateAmount: Number(raw.rateAmount),
        intervalMinutes: Number(raw.intervalMinutes),
        durationRoundingMode: Number(raw.durationRoundingMode) as RoundingMode,
        roundDurationToMinutes: Number(raw.roundDurationToMinutes),
        amountRoundingMode: Number(raw.amountRoundingMode) as RoundingMode,
        roundAmountTo: Number(raw.roundAmountTo),
        graceMinutes: Number(raw.graceMinutes)
      })
      .subscribe({
        next: (saved) => {
          this.saving.set(false);
          this.successMessage.set(`Published version ${saved.version}.`);
          this.loadConfigs();
        },
        error: (err) => {
          this.saving.set(false);
          this.errorMessage.set(err?.error?.message ?? 'Failed to save billing configuration.');
        }
      });
  }

  roundingLabel(mode: RoundingMode): string {
    switch (mode) {
      case 1:
        return 'Ceiling';
      case 2:
        return 'Floor';
      case 3:
        return 'Nearest';
      default:
        return 'Exact';
    }
  }

  private loadConfigs(): void {
    this.loading.set(true);
    this.admin.getBillingConfigs().subscribe({
      next: (list) => {
        this.configs.set(list);
        this.loading.set(false);
        if (list.length > 0) {
          this.loadIntoForm(list[0]);
        }
      },
      error: () => this.loading.set(false)
    });
  }
}
