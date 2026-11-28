import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { Dashboard } from '../../models/request-list.model';
import { AuthService } from '../../services/auth.service';
import { RequestsListService } from '../../services/requests.service';

@Component({ selector: 'app-dashboard', standalone: true, imports: [CommonModule, RouterLink], templateUrl: './dashboard.html', styleUrl: './dashboard.scss' })
export class DashboardComponent implements OnInit {
  data?: Dashboard; loading = true; error = '';
  constructor(private requests: RequestsListService, public auth: AuthService, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void { this.load(); }
  load(): void { this.loading = true; this.error = ''; this.requests.getDashboard().pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: data => this.data = data, error: () => this.error = 'Dashboard data could not be loaded.' }); }
}
