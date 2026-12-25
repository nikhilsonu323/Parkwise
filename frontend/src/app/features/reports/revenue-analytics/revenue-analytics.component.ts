import { DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RevenueAnalytics } from '../../../core/models/reports.models';
import { ReportsService } from '../../../core/services/reports.service';
import { AppDateRangePickerComponent, DateRangeValue } from '../../../shared/app-date-range-picker.component';
import { AppSelectComponent, SelectOption } from '../../../shared/app-select.component';

type AnalyticsRange = 'week' | 'month' | '30days' | 'custom';

@Component({
  selector: 'app-revenue-analytics',
  standalone: true,
  imports: [DecimalPipe, AppSelectComponent, AppDateRangePickerComponent],
  templateUrl: './revenue-analytics.component.html'
})
export class RevenueAnalyticsComponent implements OnInit {
  private readonly reports = inject(ReportsService);

  readonly rangeOptions: SelectOption<AnalyticsRange>[] = [
    { label: 'Last 7 days', value: 'week' },
    { label: 'This month', value: 'month' },
    { label: 'Last 30 days', value: '30days' },
    { label: 'Custom range', value: 'custom' }
  ];

  readonly range = signal<AnalyticsRange>('month');
  readonly customFrom = signal(this.todayDateInput());
  readonly customTo = signal(this.todayDateInput());
  readonly analytics = signal<RevenueAnalytics | null>(null);
  readonly loading = signal(true);

  readonly maxDaily = computed(() => {
    const pts = this.analytics()?.dailyTrend ?? [];
    return Math.max(1, ...pts.map((p) => p.totalAmount));
  });

  ngOnInit(): void {
    this.loadAnalytics();
  }

  onRangeChange(val: AnalyticsRange): void {
    this.range.set(val);
    if (val !== 'custom') {
      this.loadAnalytics();
    }
  }

  onCustomRangeApply(val: DateRangeValue): void {
    this.customFrom.set(val.from);
    this.customTo.set(val.to);
    this.loadAnalytics();
  }

  barWidth(amount: number): number {
    return Math.max(4, Math.round((amount / this.maxDaily()) * 100));
  }

  private loadAnalytics(): void {
    this.loading.set(true);
    const now = new Date();
    let fromIso: string;
    let toIso = now.toISOString();

    if (this.range() === 'custom') {
      const f = this.customFrom() || this.todayDateInput();
      const t = this.customTo() || this.todayDateInput();
      fromIso = new Date(`${f}T00:00:00`).toISOString();
      toIso = new Date(`${t}T23:59:59.999`).toISOString();
    } else if (this.range() === 'week') {
      fromIso = new Date(now.getTime() - 7 * 24 * 60 * 60 * 1000).toISOString();
    } else if (this.range() === '30days') {
      fromIso = new Date(now.getTime() - 30 * 24 * 60 * 60 * 1000).toISOString();
    } else {
      fromIso = new Date(now.getFullYear(), now.getMonth(), 1).toISOString();
    }

    this.reports.getAnalytics(fromIso, toIso).subscribe({
      next: (res) => {
        this.analytics.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  private todayDateInput(): string {
    const d = new Date();
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
  }
}
