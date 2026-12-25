import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import {
  AdminResetPasswordResponse,
  BillingConfig,
  CreateEmployeeRequest,
  CreateEmployeeResponse,
  EmployeeListItem,
  Role,
  UpdateEmployeeRequest,
  UpsertBillingConfigRequest,
  UpsertVehicleTypeRequest
} from '../models/admin.models';
import { VehicleType } from '../models/parking.models';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;

  // Vehicle Types
  createVehicleType(req: UpsertVehicleTypeRequest) {
    return this.http.post<VehicleType>(`${this.apiUrl}/vehicle-types`, req);
  }

  updateVehicleType(id: string, req: UpsertVehicleTypeRequest) {
    return this.http.put<VehicleType>(`${this.apiUrl}/vehicle-types/${id}`, req);
  }

  // Billing Configurations
  getBillingConfigs() {
    return this.http.get<BillingConfig[]>(`${this.apiUrl}/billing`);
  }

  saveBillingConfig(req: UpsertBillingConfigRequest) {
    return this.http.post<BillingConfig>(`${this.apiUrl}/billing`, req);
  }

  // Roles
  getRoles() {
    return this.http.get<Role[]>(`${this.apiUrl}/roles`);
  }

  // Employees
  getEmployees() {
    return this.http.get<EmployeeListItem[]>(`${this.apiUrl}/employees`);
  }

  createEmployee(req: CreateEmployeeRequest) {
    return this.http.post<CreateEmployeeResponse>(`${this.apiUrl}/employees`, req);
  }

  updateEmployee(id: string, req: UpdateEmployeeRequest) {
    return this.http.put<EmployeeListItem>(`${this.apiUrl}/employees/${id}`, req);
  }

  resetEmployeePassword(id: string) {
    return this.http.post<AdminResetPasswordResponse>(`${this.apiUrl}/employees/${id}/reset-password`, {});
  }
}
