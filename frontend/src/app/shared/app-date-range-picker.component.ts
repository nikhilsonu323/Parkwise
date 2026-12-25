import { Component, computed, input, output, signal } from '@angular/core';
import { Calendar, ChevronLeft, ChevronRight, LucideAngularModule } from 'lucide-angular';

export interface DateRangeValue {
  from: string; // YYYY-MM-DD
  to: string;   // YYYY-MM-DD
}

@Component({
  selector: 'app-date-range-picker',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './app-date-range-picker.component.html'
})
export class AppDateRangePickerComponent {
  readonly from = input.required<string>();
  readonly to = input.required<string>();
  readonly rangeApply = output<DateRangeValue>();

  readonly open = signal(false);
  readonly pickerMode = signal<'days' | 'months'>('days');
  readonly calendarIcon = Calendar;
  readonly prevIcon = ChevronLeft;
  readonly nextIcon = ChevronRight;
  readonly weekDays = ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa'];
  readonly monthNames = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

  readonly viewMonth = signal<Date>(this.startOfMonth(new Date()));
  private readonly draftFrom = signal<string | null>(null);
  private readonly draftTo = signal<string | null>(null);

  readonly viewYear = computed(() => this.viewMonth().getFullYear());
  readonly leftMonthLabel = computed(() => this.formatMonthYear(this.viewMonth()));
  readonly rightMonthLabel = computed(() => this.formatMonthYear(this.addMonths(this.viewMonth(), 1)));

  readonly calendars = computed(() => [
    this.buildMonth(this.viewMonth()),
    this.buildMonth(this.addMonths(this.viewMonth(), 1))
  ]);

  readonly formattedRange = computed(() => `${this.prettyDate(this.from())} – ${this.prettyDate(this.to())}`);

  readonly draftSummary = computed(() => {
    const f = this.draftFrom() ?? this.from();
    const t = this.draftTo() ?? this.to();
    return `${this.prettyDate(f)} → ${this.prettyDate(t)}`;
  });

  toggleMonthPicker(): void {
    this.pickerMode.set(this.pickerMode() === 'days' ? 'months' : 'days');
  }

  shiftYear(delta: number): void {
    const cur = this.viewMonth();
    this.viewMonth.set(new Date(cur.getFullYear() + delta, cur.getMonth(), 1));
  }

  selectMonth(monthIndex: number): void {
    this.viewMonth.set(new Date(this.viewMonth().getFullYear(), monthIndex, 1));
    this.pickerMode.set('days');
  }

  prevMonth(): void {
    this.viewMonth.set(this.addMonths(this.viewMonth(), -1));
  }

  nextMonth(): void {
    this.viewMonth.set(this.addMonths(this.viewMonth(), 1));
  }

  pickDate(date: Date): void {
    const iso = this.toIsoDate(date);
    const f = this.draftFrom();
    const t = this.draftTo();

    if (!f || (f && t)) {
      this.draftFrom.set(iso);
      this.draftTo.set(null);
      return;
    }

    if (iso < f) {
      this.draftTo.set(f);
      this.draftFrom.set(iso);
    } else {
      this.draftTo.set(iso);
    }
  }

  cellClass(date: Date): string {
    const iso = this.toIsoDate(date);
    const f = this.draftFrom() ?? this.from();
    const t = this.draftTo() ?? (this.draftFrom() ? this.draftFrom()! : this.to());

    if (iso === f || iso === t) {
      return 'bg-primary text-white font-bold';
    }
    if (iso > f && iso < t) {
      return 'bg-primary-soft text-primary font-semibold';
    }
    return 'text-ink hover:bg-bg';
  }

  apply(): void {
    const f = this.draftFrom() ?? this.from();
    const t = this.draftTo() ?? f;
    this.open.set(false);
    this.pickerMode.set('days');
    this.rangeApply.emit({ from: f, to: t });
  }

  private buildMonth(monthStart: Date): { title: string; cells: (Date | null)[] } {
    const year = monthStart.getFullYear();
    const month = monthStart.getMonth();
    const firstDay = new Date(year, month, 1).getDay();
    const daysInMonth = new Date(year, month + 1, 0).getDate();

    const cells: (Date | null)[] = [];
    for (let i = 0; i < firstDay; i++) cells.push(null);
    for (let d = 1; d <= daysInMonth; d++) cells.push(new Date(year, month, d));

    return { title: this.formatMonthYear(monthStart), cells };
  }

  private startOfMonth(d: Date): Date {
    return new Date(d.getFullYear(), d.getMonth(), 1);
  }

  private addMonths(d: Date, delta: number): Date {
    return new Date(d.getFullYear(), d.getMonth() + delta, 1);
  }

  private formatMonthYear(d: Date): string {
    return d.toLocaleDateString('en-IN', { month: 'short', year: 'numeric' });
  }

  private prettyDate(iso: string): string {
    const d = new Date(`${iso}T00:00:00`);
    return d.toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
  }

  private toIsoDate(d: Date): string {
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
  }
}
