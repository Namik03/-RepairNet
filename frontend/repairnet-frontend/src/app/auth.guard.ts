import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivateFn, Router } from '@angular/router';
import { AuthService } from './services/auth.service';
import { UserRole } from './models/auth.model';

export const authGuard: CanActivateFn = (_route, state) => { const auth = inject(AuthService); return auth.isAuthenticated() ? true : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } }); };
export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => { const auth = inject(AuthService); const roles = (route.data['roles'] ?? []) as UserRole[]; return roles.length === 0 || auth.hasRole(...roles) ? true : inject(Router).createUrlTree(['/forbidden']); };
export const dashboardRedirectGuard: CanActivateFn = () => inject(Router).createUrlTree([inject(AuthService).dashboardUrl()]);
