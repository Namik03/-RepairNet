export type UserRole = 'Tenant' | 'Contractor' | 'Manager' | 'Administrator';
export interface AuthUser { userId: number; email: string; firstName: string; lastName: string; role: UserRole; roleId: number; defaultBuildingId: number | null; token: string; expiresAt: string; }
export interface LoginRequest { email: string; password: string; }
export interface RegisterRequest { firstName: string; lastName: string; email: string; password: string; phoneNumber?: string; defaultBuildingId: number; unitId: number; }
export interface RegistrationBuilding { id: number; name: string; units: { id: number; name: string }[]; }
export interface UserProfile { userId: number; firstName: string; lastName: string; email: string; phoneNumber: string | null; role: UserRole; buildingId: number | null; buildingName: string | null; unitNumber: number | null; contractorName: string | null; specialization: string | null; }
