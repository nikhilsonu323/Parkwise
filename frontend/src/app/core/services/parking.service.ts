import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import {
  CompleteExitRequest,
  CreateVehicleEntryRequest,
  DashboardSummary,
  ExitLookupResponse,
  ParkingSession,
  VehicleType
} from '../models/parking.models';

@Injectable({ providedIn: 'root' })
export class ParkingService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;

  getVehicleTypes(activeOnly = true) {
    return this.http.get<VehicleType[]>(`${this.apiUrl}/vehicle-types`, {
      params: new HttpParams().set('activeOnly', activeOnly)
    });
  }

  getDashboard() {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/parking/dashboard`);
  }

  registerEntry(request: CreateVehicleEntryRequest) {
    return this.http.post<ParkingSession>(`${this.apiUrl}/parking/entry`, request);
  }

  getActiveSessions(search?: string, vehicleTypeId?: string | null) {
    let params = new HttpParams();
    if (search?.trim()) params = params.set('search', search.trim());
    if (vehicleTypeId) params = params.set('vehicleTypeId', vehicleTypeId);
    return this.http.get<ParkingSession[]>(`${this.apiUrl}/parking/active`, { params });
  }

  lookupForExit(query: string) {
    return this.http.get<ExitLookupResponse>(`${this.apiUrl}/parking/exit/lookup`, {
      params: new HttpParams().set('query', query.trim())
    });
  }

  completeExit(sessionId: string, request: CompleteExitRequest) {
    return this.http.post<ParkingSession>(`${this.apiUrl}/parking/${sessionId}/exit`, request);
  }

  getReceipt(sessionId: string) {
    return this.http.get<ParkingSession>(`${this.apiUrl}/parking/${sessionId}/receipt`);
  }
}
