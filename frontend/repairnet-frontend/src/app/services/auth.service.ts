import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthUser, LoginRequest, RegisterRequest, RegistrationBuilding, UserProfile, UserRole } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'repairnet.session';
  private readonly current = signal<AuthUser | null>(this.restore());
  readonly user = this.current.asReadonly();
  readonly isAuthenticated = computed(() => this.current() !== null);
  constructor(private http: HttpClient, private router: Router) {}
  login(body: LoginRequest): Observable<AuthUser> { return this.http.post<AuthUser>(`${environment.apiUrl}/Auth/login`, body).pipe(tap(user => this.store(user))); }
  register(body: RegisterRequest): Observable<AuthUser> { return this.http.post<AuthUser>(`${environment.apiUrl}/Auth/register`, body).pipe(tap(user => this.store(user))); }
  registrationOptions(): Observable<RegistrationBuilding[]> { return this.http.get<RegistrationBuilding[]>(`${environment.apiUrl}/Auth/registration-options`); }
  profile(): Observable<UserProfile> { return this.http.get<UserProfile>(`${environment.apiUrl}/Auth/profile`); }
  hasRole(...roles: UserRole[]): boolean { const role = this.current()?.role; return role ? roles.includes(role) : false; }
  dashboardUrl(role = this.current()?.role): string { if (role === 'Contractor') return '/contractor/dashboard'; if (role === 'Manager' || role === 'Administrator') return '/manager/requests'; return '/tenant/dashboard'; }
  logout(redirect = true): void { localStorage.removeItem(this.storageKey); this.current.set(null); if (redirect) void this.router.navigate(['/login']); }
  private store(user: AuthUser): void { localStorage.setItem(this.storageKey, JSON.stringify(user)); this.current.set(user); }
  private restore(): AuthUser | null { try { const raw = localStorage.getItem(this.storageKey); if (!raw) return null; const user = JSON.parse(raw) as AuthUser; if (!user.token || new Date(user.expiresAt).getTime() <= Date.now()) { localStorage.removeItem(this.storageKey); return null; } return user; } catch { localStorage.removeItem(this.storageKey); return null; } }
}
