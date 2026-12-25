import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Search } from 'lucide-angular';
import { VehicleType } from '../../../core/models/parking.models';
import { ParkingHistoryResponse } from '../../../core/models/reports.models';
import { ParkingService } from '../../../core/services/parking.service';
import { ReportsService } from '../../../core/services/reports.service';
import { AppDateRangePickerComponent, DateRangeValue } from '../../../shared/app-date-range-picker.component';
import { AppSelectComponent, SelectOption } from '../../../shared/app-select.component';

type HistoryPreset = 'today' | 'week' | 'month' | 'all' | 'custom';

@Component({
  selector: 'app-parking-history',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink, LucideAngularModule, AppSelectComponent, AppDateRangePickerComponent],
  templateUrl: './parking-history.component.html'
})
export class ParkingHistoryComponent implements OnInit {
  private readonly reports = inject(ReportsService);
  private readonly parking = inject(ParkingService);

  readonly searchIcon = Search;

  readonly presetOptions: SelectOption<HistoryPreset>[] = [
    { label: 'Today', value: 'today' },
    { label: 'Last 7 days', value: 'week' },
    { label: 'This month', value: 'month' },
    { label: 'All time', value: 'all' },
    { label: 'Custom range', value: 'custom' }
  ];

  readonly vehicleTypes = signal<VehicleType[]>([]);
  readonly vehicleTypeOptions = computed<SelectOption<string>[]>(() => [
    { label: 'All vehicle types', value: '' },
    ...this.vehicleTypes().map((vt) => ({ label: vt.name, value: vt.id }))
  ]);

  readonly data = signal<ParkingHistoryResponse | null>(null);
  readonly loading = signal(true);
  readonly search = signal('');
  readonly preset = signal<HistoryPreset>('month');
  readonly customFrom = signal(this.todayDateInput());
  readonly customTo = signal(this.todayDateInput());
  readonly selectedTypeId = signal<string | null>(null);

  ngOnInit(): void {
    this.parking.getVehicleTypes(false).subscribe({
      next: (types) => this.vehicleTypes.set(types)
    });
    this.loadHistory();
  }

  onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
    this.loadHistory();
  }

  onPresetChange(val: HistoryPreset): void {
    this.preset.set(val);
    if (val !== 'custom') {
      this.loadHistory();
    }
  }

  onCustomRangeApply(val: DateRangeValue): void {
    this.customFrom.set(val.from);
    this.customTo.set(val.to);
    this.loadHistory();
  }

  onTypeChange(val: string): void {
    this.selectedTypeId.set(val || null);
    this.loadHistory();
  }

  private loadHistory(): void {
    this.loading.set(true);
    const { from, to } = this.computeRange(this.preset());

    this.reports.getHistory(from, to, this.selectedTypeId(), this.search()).subscribe({
      next: (res) => {
        this.data.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  private computeRange(p: HistoryPreset): { from?: string; to?: string } {
    if (p === 'all') return {};
    if (p === 'custom') {
      const f = this.customFrom() || this.todayDateInput();
      const t = this.customTo() || this.todayDateInput();
      return {
        from: new Date(`${f}T00:00:00`).toISOString(),
        to: new Date(`${t}T23:59:59.999`).toISOString()
      };
    }

    const now = new Date();
    const to = now.toISOString();

    if (p === 'today') {
      const start = new Date(now.getFullYear(), now.getMonth(), now.getDate());
      return { from: start.toISOString(), to };
    }
    if (p === 'week') {
      const start = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000);
      return { from: start.toISOString(), to };
    }
    const startOfMonth = new Date(now.getFullYear(), now.getMonth(), 1);
    return { from: startOfMonth.toISOString(), to };
  }

  private todayDateInput(): string {
    const d = new Date();
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
  }
}
