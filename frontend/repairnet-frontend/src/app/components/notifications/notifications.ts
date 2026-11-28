import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { NotificationItem } from '../../models/request-list.model';
import { NotificationsService } from '../../services/notifications.service';

@Component({ selector: 'app-notifications', standalone: true, imports: [CommonModule], templateUrl: './notifications.html', styleUrl: './notifications.scss' })
export class NotificationsComponent implements OnInit {
  notifications: NotificationItem[] = []; loading = true; error = '';
  constructor(private service: NotificationsService, private router: Router, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void { this.load(); }
  load(): void { this.loading = true; this.error = ''; this.service.getAll().pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: data => this.notifications = data, error: () => this.error = 'Notifications could not be loaded.' }); }
  open(item: NotificationItem): void { const navigate = () => { if (item.requestId) void this.router.navigate(['/requests', item.requestId]); }; if (item.isRead) navigate(); else this.service.markRead(item.id).subscribe({ next: () => { item.isRead = true; this.cdr.markForCheck(); navigate(); }, error: () => { this.error = 'The notification could not be updated.'; this.cdr.markForCheck(); } }); }
  markAll(): void { this.service.markAllRead().subscribe({ next: () => { this.notifications.forEach(item => item.isRead = true); this.cdr.markForCheck(); }, error: () => { this.error = 'Notifications could not be updated.'; this.cdr.markForCheck(); } }); }
}
