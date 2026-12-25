export type ParkingSessionStatus = 1 | 2 | 3; // 1 = Active, 2 = Completed, 3 = Cancelled
export type PaymentMethod = 1 | 2; // 1 = Cash, 2 = Upi

export interface VehicleType {
  id: string;
  name: string;
  iconKey: string;
  sortOrder: number;
  isActive: boolean;
}

export interface CreateVehicleEntryRequest {
  registrationNumber: string;
  vehicleTypeId: string;
  remarks?: string | null;
}

export interface ParkingSession {
  id: string;
  receiptNumber: string;
  registrationNumber: string;
  vehicleTypeId: string;
  vehicleTypeName: string;
  vehicleTypeIconKey: string;
  entryTime: string;
  exitTime: string | null;
  status: ParkingSessionStatus;
  enteredByName: string;
  exitedByName: string | null;
  calculatedDurationMinutes: number | null;
  billableDurationMinutes: number | null;
  calculatedAmount: number | null;
  finalAmount: number | null;
  isOverridden: boolean;
  overrideReason: string | null;
  paymentMethod: PaymentMethod | null;
  paidAt: string | null;
  remarks: string | null;
}

export interface ExitCalculationPreview {
  actualDurationMinutes: number;
  billableDurationMinutes: number;
  rateAmount: number;
  intervalMinutes: number;
  roundingSummary: string;
  calculatedAmount: number;
  billingConfigVersion: number;
}

export interface ExitLookupResponse {
  session: ParkingSession;
  preview: ExitCalculationPreview;
}

export interface CompleteExitRequest {
  paymentMethod: PaymentMethod;
  overrideAmount?: number | null;
  overrideReason?: string | null;
}

export interface DashboardSummary {
  todayCollection: number;
  currentlyParkedCount: number;
  vehiclesTodayCount: number;
  exitedTodayCount: number;
  recentActivity: ParkingSession[];
}
