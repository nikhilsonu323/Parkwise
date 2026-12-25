import { Component, computed, input, output, signal } from '@angular/core';
import { Check, ChevronDown, LucideAngularModule } from 'lucide-angular';

export interface SelectOption<T = string | number> {
  label: string;
  value: T;
}

@Component({
  selector: 'app-select',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './app-select.component.html'
})
export class AppSelectComponent<T = string | number> {
  readonly options = input.required<SelectOption<T>[]>();
  readonly value = input.required<T>();
  readonly placeholder = input('Select...');
  readonly buttonClass = input('h-11 bg-bg');

  readonly valueChange = output<T>();

  readonly open = signal(false);
  readonly chevronIcon = ChevronDown;
  readonly checkIcon = Check;

  readonly selectedLabel = computed(() => {
    const match = this.options().find((o) => o.value === this.value());
    return match ? match.label : this.placeholder();
  });

  toggle(): void {
    this.open.set(!this.open());
  }

  select(val: T): void {
    this.open.set(false);
    this.valueChange.emit(val);
  }
}
