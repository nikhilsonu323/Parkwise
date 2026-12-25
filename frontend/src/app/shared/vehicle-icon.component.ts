import { Component, computed, input } from '@angular/core';
import { Bus, Car, LucideAngularModule, Tractor, Truck } from 'lucide-angular';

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
      case 'local_shipping':
        return Truck;
      case 'agriculture':
        return Tractor;
      default:
        return Car;
    }
  });
}
