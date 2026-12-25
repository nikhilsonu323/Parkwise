import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { LucideAngularModule, Search } from 'lucide-angular';
import { ExitLookupResponse, PaymentMethod } from '../../../core/models/parking.models';
import { AuthService } from '../../../core/services/auth.service';
import { ParkingService } from '../../../core/services/parking.service';

@Component({
  selector: 'app-vehicle-exit',
  standalone: true,
  imports: [FormsModule, DatePipe, DecimalPipe, LucideAngularModule],
  templateUrl: './vehicle-exit.component.html'
})
export class VehicleExitComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly parking = inject(ParkingService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly searchIcon = Search;

  readonly query = signal('');
  readonly searching = signal(false);
  readonly completing = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly lookupResult = signal<ExitLookupResponse | null>(null);

  readonly paymentMethod = signal<PaymentMethod>(1);
  readonly overrideOpen = signal(false);
  readonly overrideAmount = signal<number | null>(null);
  readonly overrideReason = signal('');

  readonly effectiveAmount = computed(() => {
    const res = this.lookupResult();
    if (!res) return 0;
    if (this.overrideOpen() && this.overrideAmount() !== null && !Number.isNaN(this.overrideAmount())) {
      return this.overrideAmount()!;
    }
    return res.preview.calculatedAmount;
  });

  ngOnInit(): void {
    const initialQuery = this.route.snapshot.queryParamMap.get('query');
    if (initialQuery) {
      this.query.set(initialQuery);
      this.lookup();
    }
  }

  lookup(): void {
    const q = this.query().trim();
    if (!q) {
      this.errorMessage.set('Enter a vehicle registration number or receipt number.');
      return;
    }

    this.searching.set(true);
    this.errorMessage.set(null);
    this.lookupResult.set(null);
    this.overrideOpen.set(false);
    this.overrideAmount.set(null);
    this.overrideReason.set('');

    this.parking.lookupForExit(q).subscribe({
      next: (res) => {
        this.searching.set(false);
        this.lookupResult.set(res);
      },
      error: (err) => {
        this.searching.set(false);
        this.errorMessage.set(err?.error?.message ?? 'No active session found.');
      }
    });
  }

  toggleOverride(): void {
    const next = !this.overrideOpen();
    this.overrideOpen.set(next);
    if (next && this.lookupResult()) {
      this.overrideAmount.set(this.lookupResult()!.preview.calculatedAmount);
    } else {
      this.overrideAmount.set(null);
      this.overrideReason.set('');
    }
  }

  completeExit(): void {
    const data = this.lookupResult();
    if (!data) return;

    if (this.overrideOpen() && !this.overrideReason().trim()) {
      this.errorMessage.set('Please provide a reason for the billing override.');
      return;
    }

    this.completing.set(true);
    this.errorMessage.set(null);

    this.parking
      .completeExit(data.session.id, {
        paymentMethod: this.paymentMethod(),
        overrideAmount: this.overrideOpen() ? this.overrideAmount() : null,
        overrideReason: this.overrideOpen() ? this.overrideReason().trim() : null
      })
      .subscribe({
        next: (completed) => {
          this.completing.set(false);
          void this.router.navigate(['/receipt', completed.id]);
        },
        error: (err) => {
          this.completing.set(false);
          this.errorMessage.set(err?.error?.message ?? 'Payment save failed. Please try again.');
        }
      });
  }

  formatDuration(minutes: number): string {
    const days = Math.floor(minutes / 1440);
    const hrs = Math.floor((minutes % 1440) / 60);
    const mins = minutes % 60;
    const parts = [];
    if (days > 0) parts.push(`${days} day${days > 1 ? 's' : ''}`);
    if (hrs > 0) parts.push(`${hrs} hr${hrs > 1 ? 's' : ''}`);
    if (days === 0 && mins > 0) parts.push(`${mins} min`);
    return parts.join(', ') || '1 min';
  }
}
