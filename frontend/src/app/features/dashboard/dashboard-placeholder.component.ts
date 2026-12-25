import { Component, inject } from '@angular/core';
import { LogOut, LucideAngularModule } from 'lucide-angular';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-dashboard-placeholder',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './dashboard-placeholder.component.html'
})
export class DashboardPlaceholderComponent {
  readonly auth = inject(AuthService);
  readonly logoutIcon = LogOut;
}
