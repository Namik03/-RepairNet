import { Routes } from '@angular/router';
import { authGuard, dashboardRedirectGuard, roleGuard } from './auth.guard';
import { HomeComponent } from './components/home/home';
import { Login } from './components/login/login';
import { Signup } from './components/signup/signup';
import { RequestsListComponent } from './components/requests/requests-list/requests-list';
import { RequestDetailComponent } from './components/requests/request-detail/request-detail';
import { DashboardComponent } from './components/dashboard/dashboard';
import { NotificationsComponent } from './components/notifications/notifications';
import { ForbiddenComponent } from './components/forbidden/forbidden';
import { ProfileComponent } from './components/profile/profile';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  { path: 'dashboard', component: ForbiddenComponent, canActivate: [authGuard, dashboardRedirectGuard] },
  { path: 'tenant/dashboard', component: DashboardComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Tenant'] } },
  { path: 'contractor/dashboard', component: DashboardComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Contractor'] } },
  { path: 'requests', component: RequestsListComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Tenant'] } },
  { path: 'request-list', redirectTo: 'requests' },
  { path: 'requests/history', component: RequestsListComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Tenant'], completed: true } },
  { path: 'contractor/assignments', component: RequestsListComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Contractor'], contractor: true } },
  { path: 'contractor/archive', component: RequestsListComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Contractor'], contractor: true, completed: true } },
  { path: 'manager/requests', component: RequestsListComponent, canActivate: [authGuard, roleGuard], data: { roles: ['Manager', 'Administrator'] } },
  { path: 'requests/:id', component: RequestDetailComponent, canActivate: [authGuard] },
  { path: 'notifications', component: NotificationsComponent, canActivate: [authGuard] },
  { path: 'profile', component: ProfileComponent, canActivate: [authGuard] },
  { path: 'forbidden', component: ForbiddenComponent, canActivate: [authGuard] },
  { path: '**', redirectTo: '' }
];
