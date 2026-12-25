import { ParkingSession } from './parking.models';

export interface ParkingHistoryResponse {
  totalCollection: number;
  totalSessions: number;
  cashTotal: number;
  upiTotal: number;
  sessions: ParkingSession[];
}

export interface DailyRevenuePoint {
  dateLabel: string;
  totalAmount: number;
  cashAmount: number;
  upiAmount: number;
  sessionsCount: number;
}

export interface RevenueAnalytics {
  totalCollection: number;
  completedSessions: number;
  cashTotal: number;
  upiTotal: number;
  cashPercentage: number;
  upiPercentage: number;
  dailyTrend: DailyRevenuePoint[];
}
