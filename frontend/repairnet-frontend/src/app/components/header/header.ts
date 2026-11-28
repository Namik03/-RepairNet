import { CommonModule } from '@angular/common';
import { Component, DestroyRef, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter, timer } from 'rxjs';
import { AuthService } from '../../services/auth.service';
import { NotificationsService } from '../../services/notifications.service';

@Component({ selector: 'app-header', standalone: true, imports: [CommonModule, RouterLink, RouterLinkActive], templateUrl: './header.html', styleUrl: './header.scss' })
export class Header {
  readonly unread = signal(0); menuOpen = false;
  constructor(public auth: AuthService, notifications: NotificationsService, destroyRef: DestroyRef, router: Router) { timer(0, 30000).pipe(takeUntilDestroyed(destroyRef)).subscribe(() => { if (!auth.isAuthenticated()) { this.unread.set(0); return; } notifications.unreadCount().subscribe({ next: value => this.unread.set(value.count), error: () => undefined }); }); router.events.pipe(filter(event => event instanceof NavigationEnd), takeUntilDestroyed(destroyRef)).subscribe(() => this.menuOpen = false); }
  logout(): void { this.menuOpen = false; this.auth.logout(); }
}
