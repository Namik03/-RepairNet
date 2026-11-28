import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { environment } from '../environments/environment';
import { AuthService } from './services/auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService); const router = inject(Router); const user = auth.user();
  const isApi = request.url === environment.apiUrl || request.url.startsWith(`${environment.apiUrl}/`);
  const authorized = isApi && user ? request.clone({ setHeaders: { Authorization: `Bearer ${user.token}` } }) : request;
  return next(authorized).pipe(catchError((error: HttpErrorResponse) => { if (isApi && error.status === 401 && !request.url.includes('/Auth/login')) auth.logout(); if (isApi && error.status === 403) void router.navigate(['/forbidden']); return throwError(() => error); }));
};
