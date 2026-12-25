import { Component, computed, input } from '@angular/core';
import {
  Bike,
  Bus,
  BusFront,
  Car,
  CarTaxiFront,
  Caravan,
  Container,
  Forklift,
  LucideAngularModule,
  Tractor,
  Truck
} from 'lucide-angular';

@Component({
  selector: 'app-vehicle-icon',
  standalone: true,
  imports: [LucideAngularModule],
  template: `<lucide-icon [img]="iconImg()" [class]="cssClass()" />`
})
export class VehicleIconComponent {
  readonly iconKey = input.required<string>();
  readonly cssClass = input('w-4 h-4');

  readonly iconImg = computed(() => {
    switch (this.iconKey()) {
      case 'directions_bus':
        return Bus;
      case 'bus_front':
        return BusFront;
      case 'local_shipping':
        return Truck;
      case 'two_wheeler':
        return Bike;
      case 'agriculture':
        return Tractor;
      case 'container':
        return Container;
      case 'forklift':
        return Forklift;
      case 'caravan':
        return Caravan;
      case 'taxi':
        return CarTaxiFront;
      default:
        return Car;
    }
  });
}
