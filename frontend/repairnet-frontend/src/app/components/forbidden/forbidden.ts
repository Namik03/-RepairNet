import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
@Component({ selector: 'app-forbidden', standalone: true, imports: [RouterLink], template: '<main class="page-shell"><div class="container py-5"><div class="empty-panel"><h1>Access denied</h1><p>Your account does not have permission to open this page.</p><a class="btn btn-primary" routerLink="/dashboard">Return to dashboard</a></div></div></main>' })
export class ForbiddenComponent {}
