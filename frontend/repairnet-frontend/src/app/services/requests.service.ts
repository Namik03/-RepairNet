import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ContractorWorker, CreateRequestModel, Dashboard, LookupItem, Material, RequestsListModel } from '../models/request-list.model';

export interface RequestFilters { buildingId?: number | null; statusId?: number | null; issueTypeId?: number | null; priorityId?: number | null; completed?: boolean | null; search?: string; sort?: string; }

@Injectable({ providedIn: 'root' })
export class RequestsListService {
  private readonly base = `${environment.apiUrl}/MaintenanceRequest`;
  constructor(private http: HttpClient) {}

  getRequests(filters: RequestFilters = {}): Observable<RequestsListModel[]> {
    let params = new HttpParams();
    Object.entries(filters).forEach(([key, value]) => { if (value !== null && value !== undefined && value !== '') params = params.set(key, String(value)); });
    return this.http.get<RequestsListModel[]>(this.base, { params });
  }
  getRequest(id: number): Observable<RequestsListModel> { return this.http.get<RequestsListModel>(`${this.base}/${id}`); }
  getDashboard(): Observable<Dashboard> { return this.http.get<Dashboard>(`${this.base}/dashboard`); }
  getBuildings(): Observable<LookupItem[]> { return this.http.get<LookupItem[]>(`${environment.apiUrl}/Buildings`); }
  getStatuses(): Observable<LookupItem[]> { return this.http.get<LookupItem[]>(`${environment.apiUrl}/RequestStatusControler`); }
  getUnits(buildingId: number): Observable<LookupItem[]> { return this.http.get<LookupItem[]>(`${environment.apiUrl}/Unit`, { params: { buildingId } }); }
  getIssueTypes(): Observable<LookupItem[]> { return this.http.get<LookupItem[]>(`${environment.apiUrl}/IssueType`); }
  getPriorities(): Observable<LookupItem[]> { return this.http.get<LookupItem[]>(`${environment.apiUrl}/Priority`); }
  getWorkers(): Observable<ContractorWorker[]> { return this.http.get<ContractorWorker[]>(`${environment.apiUrl}/workflow/workers`); }
  createRequest(value: CreateRequestModel): Observable<{ id: number }> { const body = this.requestForm(value); return this.http.post<{ id: number }>(this.base, body); }
  updateRequest(id: number, value: { title: string; description: string; issueTypeId: number; priorityId: number }): Observable<void> { return this.http.put<void>(`${this.base}/${id}`, value); }
  addComment(id: number, text: string, photos: File[]): Observable<void> { const body = new FormData(); body.append('text', text); photos.forEach(file => body.append('photos', file)); return this.http.post<void>(`${this.base}/${id}/comments`, body); }
  rate(id: number, score: number, feedback: string): Observable<void> { return this.http.post<void>(`${this.base}/${id}/rating`, { score, feedback }); }
  attachmentUrl(id: number): string { return `${this.base}/attachments/${id}`; }
  getAttachment(id: number): Observable<Blob> { return this.http.get(`${this.base}/attachments/${id}`, { responseType: 'blob' }); }
  assign(requestId: number, workerId: number, notes: string, plannedStart?: string, plannedEnd?: string): Observable<void> { return this.http.post<void>(`${environment.apiUrl}/workflow/requests/${requestId}/assign`, { workerId, notes, plannedStart: plannedStart ? new Date(plannedStart).toISOString() : null, plannedEnd: plannedEnd ? new Date(plannedEnd).toISOString() : null }); }
  rejectRequest(requestId: number, note: string): Observable<void> { return this.http.post<void>(`${environment.apiUrl}/workflow/requests/${requestId}/reject`, { note }); }
  getAssignments(completed = false, search = '', issueTypeId?: number | null, completedFrom = '', completedTo = ''): Observable<RequestsListModel[]> { let params = new HttpParams().set('completed', completed).set('search', search); if (issueTypeId) params = params.set('issueTypeId', issueTypeId); if (completedFrom) params = params.set('completedFrom', completedFrom); if (completedTo) params = params.set('completedTo', completedTo); return this.http.get<RequestsListModel[]>(`${environment.apiUrl}/workflow/assignments`, { params }); }
  accept(assignmentId: number): Observable<void> { return this.http.post<void>(`${environment.apiUrl}/workflow/assignments/${assignmentId}/accept`, {}); }
  reject(assignmentId: number, note: string): Observable<void> { return this.http.post<void>(`${environment.apiUrl}/workflow/assignments/${assignmentId}/reject`, { note }); }
  start(assignmentId: number): Observable<void> { return this.http.post<void>(`${environment.apiUrl}/workflow/assignments/${assignmentId}/start`, {}); }
  updateWorkOrder(assignmentId: number, body: { plannedStart?: string; plannedEnd?: string; description?: string; contractorNotes?: string; materials: Material[] }): Observable<void> { return this.http.put<void>(`${environment.apiUrl}/workflow/assignments/${assignmentId}/work-order`, body); }
  resolve(assignmentId: number, value: { description: string; contractorNotes: string; materials: Material[]; photos: File[] }): Observable<void> { const body = new FormData(); body.append('description', value.description); body.append('contractorNotes', value.contractorNotes); value.materials.forEach((m, i) => { body.append(`materials[${i}].name`, m.name); body.append(`materials[${i}].quantity`, String(m.quantity)); body.append(`materials[${i}].unit`, m.unit); if (m.unitPrice !== null) body.append(`materials[${i}].unitPrice`, String(m.unitPrice)); }); value.photos.forEach(file => body.append('photos', file)); return this.http.post<void>(`${environment.apiUrl}/workflow/assignments/${assignmentId}/resolve`, body); }

  private requestForm(value: CreateRequestModel): FormData { const body = new FormData(); body.append('title', value.title); body.append('description', value.description); body.append('buildingId', String(value.buildingId)); if (value.unitId !== null) body.append('unitId', String(value.unitId)); if (value.commonAreaLocation) body.append('commonAreaLocation', value.commonAreaLocation); body.append('priorityId', String(value.priorityId)); body.append('issueTypeId', String(value.issueTypeId)); value.photos.forEach(file => body.append('photos', file)); return body; }
}
