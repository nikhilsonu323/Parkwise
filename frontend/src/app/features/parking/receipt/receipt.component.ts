import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { LucideAngularModule, Printer } from 'lucide-angular';
import { ParkingSession } from '../../../core/models/parking.models';
import { ParkingService } from '../../../core/services/parking.service';

@Component({
  selector: 'app-receipt',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink, LucideAngularModule],
  templateUrl: './receipt.component.html'
})
export class ReceiptComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly parking = inject(ParkingService);

  readonly printerIcon = Printer;
  readonly loading = signal(true);
  readonly session = signal<ParkingSession | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      this.loading.set(false);
      return;
    }

    this.parking.getReceipt(id).subscribe({
      next: (res) => {
        this.session.set(res);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  print(): void {
    window.print();
  }

  formatDuration(minutes: number): string {
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return `${hrs} hr ${mins} min`;
  }
}
