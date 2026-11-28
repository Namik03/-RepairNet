import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { NotificationItem } from '../models/request-list.model';

@Injectable({ providedIn: 'root' })
export class NotificationsService {
  private readonly base = `${environment.apiUrl}/Notifications`;
  constructor(private http: HttpClient) {}
  getAll(unreadOnly = false): Observable<NotificationItem[]> { return this.http.get<NotificationItem[]>(this.base, { params: { unreadOnly } }); }
  unreadCount(): Observable<{ count: number }> { return this.http.get<{ count: number }>(`${this.base}/unread-count`); }
  markRead(id: number): Observable<void> { return this.http.put<void>(`${this.base}/${id}/read`, {}); }
  markAllRead(): Observable<void> { return this.http.put<void>(`${this.base}/read-all`, {}); }
}
