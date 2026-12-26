export interface LoginRequest {
  identifier: string;
  password: string;
}

export interface EmployeeProfile {
  id: string;
  employeeCode: string;
  fullName: string;
  phone: string;
  email: string | null;
  mustChangePassword: boolean;
  roles: string[];
  privileges: string[];
}

export interface LoginResponse {
  accessToken: string;
  expiresAt: string;
  user: EmployeeProfile;
}

export interface SetPasswordRequest {
  currentPassword?: string | null;
  newPassword: string;
}

export interface ForgotPasswordOtpRequest {
  email: string;
}

export interface ResetPasswordWithOtpRequest {
  email: string;
  otp: string;
  newPassword: string;
}

export interface ResetPasswordWithPassKeyRequest {
  identifier: string;
  passKey: string;
  newPassword: string;
}
