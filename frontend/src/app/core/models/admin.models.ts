import { VehicleType } from './parking.models';

export type RoundingMode = 1 | 2 | 3 | 4; // 1 = Ceiling, 2 = Floor, 3 = Nearest, 4 = Exact

export interface UpsertVehicleTypeRequest {
  name: string;
  iconKey: string;
  sortOrder: number;
  isActive: boolean;
}

export interface BillingConfig {
  id: string;
  vehicleTypeId: string | null;
  vehicleTypeName: string | null;
  rateAmount: number;
  intervalMinutes: number;
  durationRoundingMode: RoundingMode;
  roundDurationToMinutes: number;
  amountRoundingMode: RoundingMode;
  roundAmountTo: number;
  graceMinutes: number;
  version: number;
  isActive: boolean;
  createdAt: string;
}

export interface UpsertBillingConfigRequest {
  vehicleTypeId: string | null;
  rateAmount: number;
  intervalMinutes: number;
  durationRoundingMode: RoundingMode;
  roundDurationToMinutes: number;
  amountRoundingMode: RoundingMode;
  roundAmountTo: number;
  graceMinutes: number;
}

export interface RoleRef {
  id: string;
  name: string;
}

export interface Role {
  id: string;
  name: string;
  description: string | null;
  isSystemRole: boolean;
  isActive: boolean;
  privilegeKeys: string[];
}

export interface EmployeeListItem {
  id: string;
  employeeCode: string;
  fullName: string;
  phone: string;
  email: string | null;
  mustChangePassword: boolean;
  isActive: boolean;
  lastLoginAt: string | null;
  roles: RoleRef[];
}

export interface CreateEmployeeRequest {
  fullName: string;
  phone: string;
  email: string | null;
  roleIds: string[];
}

export interface CreateEmployeeResponse {
  employee: EmployeeListItem;
  temporaryPassword: string;
}

export interface UpdateEmployeeRequest {
  fullName: string;
  phone: string;
  email: string | null;
  isActive: boolean;
  roleIds: string[];
}

export interface AdminResetPasswordResponse {
  employeeCode: string;
  temporaryPassword: string;
}

export type VehicleTypeItem = VehicleType;
