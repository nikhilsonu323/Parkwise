import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  EmployeeProfile,
  ForgotPasswordOtpRequest,
  LoginRequest,
  LoginResponse,
  ResetPasswordWithOtpRequest,
  ResetPasswordWithPassKeyRequest,
  SetPasswordRequest
} from '../models/auth.models';

const TOKEN_KEY = 'parkwise_access_token';
const USER_KEY = 'parkwise_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly baseUrl = `${environment.apiBaseUrl}/auth`;

  private readonly _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private readonly _user = signal<EmployeeProfile | null>(this.readStoredUser());

  readonly token = this._token.asReadonly();
  readonly user = this._user.asReadonly();
  readonly isAuthenticated = computed(() => !!this._token() && !!this._user());
  readonly mustChangePassword = computed(() => this._user()?.mustChangePassword ?? false);

  hasPrivilege(key: string): boolean {
    return this._user()?.privileges.includes(key) ?? false;
  }

  login(request: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${this.baseUrl}/login`, request)
      .pipe(tap((res) => this.persistSession(res)));
  }

  setPassword(request: SetPasswordRequest) {
    return this.http
      .post<LoginResponse>(`${this.baseUrl}/set-password`, request)
      .pipe(tap((res) => this.persistSession(res)));
  }

  requestEmailOtp(request: ForgotPasswordOtpRequest) {
    return this.http.post<{ message: string }>(`${this.baseUrl}/forgot-password/otp`, request);
  }

  resetPasswordWithOtp(request: ResetPasswordWithOtpRequest) {
    return this.http.post<{ message: string }>(`${this.baseUrl}/reset-password/otp`, request);
  }

  resetPasswordWithPassKey(request: ResetPasswordWithPassKeyRequest) {
    return this.http.post<{ message: string }>(`${this.baseUrl}/reset-password/passkey`, request);
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this._token.set(null);
    this._user.set(null);
    void this.router.navigate(['/login']);
  }

  private persistSession(res: LoginResponse): void {
    localStorage.setItem(TOKEN_KEY, res.accessToken);
    localStorage.setItem(USER_KEY, JSON.stringify(res.user));
    this._token.set(res.accessToken);
    this._user.set(res.user);
  }

  private readStoredUser(): EmployeeProfile | null {
    const raw = localStorage.getItem(USER_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as EmployeeProfile;
    } catch {
      return null;
    }
  }
}
