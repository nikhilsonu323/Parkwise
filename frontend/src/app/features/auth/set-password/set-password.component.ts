import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ArrowLeft, ArrowRight, CheckCircle2, LucideAngularModule } from 'lucide-angular';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-set-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule],
  templateUrl: './set-password.component.html'
})
export class SetPasswordComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly arrowLeftIcon = ArrowLeft;
  readonly arrowRightIcon = ArrowRight;
  readonly checkIcon = CheckCircle2;

  readonly isFirstTimeSetup = computed(() => this.auth.isAuthenticated() && this.auth.mustChangePassword());
  readonly loading = signal(false);
  readonly otpSending = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly infoMessage = signal<string | null>(null);

  readonly firstTimeForm = this.fb.nonNullable.group({
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  });

  readonly otpForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    otp: ['', [Validators.required, Validators.minLength(6)]],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  });

  submitFirstTime(): void {
    const { newPassword, confirmPassword } = this.firstTimeForm.getRawValue();
    if (newPassword.length < 8) {
      this.errorMessage.set('Password must be at least 8 characters.');
      return;
    }
    if (newPassword !== confirmPassword) {
      this.errorMessage.set('Passwords do not match.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    this.auth.setPassword({ newPassword }).subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err?.error?.message ?? 'Unable to update password.');
      }
    });
  }

  sendOtp(): void {
    const email = this.otpForm.controls.email.value.trim();
    if (!email || this.otpForm.controls.email.invalid) {
      this.errorMessage.set('Enter a valid registered email first.');
      return;
    }

    this.otpSending.set(true);
    this.errorMessage.set(null);
    this.infoMessage.set(null);

    this.auth.requestEmailOtp({ email }).subscribe({
      next: (res) => {
        this.otpSending.set(false);
        this.infoMessage.set(res.message);
      },
      error: (err) => {
        this.otpSending.set(false);
        this.errorMessage.set(err?.error?.message ?? 'Could not send OTP.');
      }
    });
  }

  submitOtpReset(): void {
    const { email, otp, newPassword, confirmPassword } = this.otpForm.getRawValue();
    if (this.otpForm.invalid) {
      this.errorMessage.set('Please complete all fields.');
      return;
    }
    if (newPassword !== confirmPassword) {
      this.errorMessage.set('Passwords do not match.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);

    this.auth.resetPasswordWithOtp({ email, otp, newPassword }).subscribe({
      next: (res) => {
        this.loading.set(false);
        this.infoMessage.set(res.message);
        setTimeout(() => void this.router.navigate(['/login']), 1200);
      },
      error: (err) => {
        this.loading.set(false);
        this.errorMessage.set(err?.error?.message ?? 'Invalid or expired OTP.');
      }
    });
  }
}
