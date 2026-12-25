import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { ParkingHistoryResponse, RevenueAnalytics } from '../models/reports.models';

@Injectable({ providedIn: 'root' })
export class ReportsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/reports`;

  getHistory(from?: string, to?: string, vehicleTypeId?: string | null, search?: string) {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    if (vehicleTypeId) params = params.set('vehicleTypeId', vehicleTypeId);
    if (search?.trim()) params = params.set('search', search.trim());
    return this.http.get<ParkingHistoryResponse>(`${this.baseUrl}/history`, { params });
  }

  getAnalytics(from?: string, to?: string) {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    return this.http.get<RevenueAnalytics>(`${this.baseUrl}/analytics`, { params });
  }
}
