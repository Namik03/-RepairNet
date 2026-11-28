import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize, forkJoin } from 'rxjs';
import { LookupItem, RequestsListModel } from '../../../models/request-list.model';
import { AuthService } from '../../../services/auth.service';
import { RequestsListService } from '../../../services/requests.service';

@Component({ selector: 'app-requests-list', standalone: true, imports: [CommonModule, FormsModule], templateUrl: './requests-list.html', styleUrls: ['./requests-list.scss'] })
export class RequestsListComponent implements OnInit, OnDestroy {
  requests: RequestsListModel[] = []; buildings: LookupItem[] = []; statuses: LookupItem[] = []; issueTypes: LookupItem[] = []; priorities: LookupItem[] = []; units: LookupItem[] = [];
  loading = false; error = ''; completed = false; contractor = false; currentPage = 1; pageSize = 8;
  filters = { buildingId: null as number | null, statusId: null as number | null, issueTypeId: null as number | null, priorityId: null as number | null, search: '', sort: 'newest', completedFrom: '', completedTo: '' };
  showCreate = false; creating = false; createError = ''; photos: File[] = []; previews: string[] = [];
  form = { title: '', description: '', buildingId: null as number | null, unitId: null as number | null, commonAreaLocation: '', issueTypeId: null as number | null, priorityId: null as number | null };
  constructor(private service: RequestsListService, public auth: AuthService, private router: Router, route: ActivatedRoute, private cdr: ChangeDetectorRef) { this.completed = Boolean(route.snapshot.data['completed']); this.contractor = Boolean(route.snapshot.data['contractor']); }
  ngOnInit(): void { forkJoin({ buildings: this.service.getBuildings(), statuses: this.service.getStatuses(), issueTypes: this.service.getIssueTypes(), priorities: this.service.getPriorities() }).subscribe({ next: result => { this.buildings = result.buildings; this.statuses = result.statuses; this.issueTypes = result.issueTypes; this.priorities = result.priorities; this.loadRequests(); }, error: () => { this.error = 'Filters could not be loaded.'; this.loadRequests(); } }); }
  ngOnDestroy(): void { this.clearPreviews(); }
  get pagedRequests(): RequestsListModel[] { const start = (this.currentPage - 1) * this.pageSize; return this.requests.slice(start, start + this.pageSize); }
  get totalPages(): number { return Math.max(1, Math.ceil(this.requests.length / this.pageSize)); }
  loadRequests(): void { this.loading = true; this.error = ''; const source = this.contractor ? this.service.getAssignments(this.completed, this.filters.search, this.filters.issueTypeId, this.filters.completedFrom, this.filters.completedTo) : this.service.getRequests({ buildingId: this.filters.buildingId, statusId: this.filters.statusId, issueTypeId: this.filters.issueTypeId, priorityId: this.filters.priorityId, search: this.filters.search, sort: this.filters.sort, completed: this.completed ? true : null }); source.pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: data => { this.requests = data; this.currentPage = 1; }, error: () => this.error = 'Requests could not be loaded. Please retry.' }); }
  changePage(delta: number): void { this.currentPage = Math.min(this.totalPages, Math.max(1, this.currentPage + delta)); }
  view(id: number): void { void this.router.navigate(['/requests', id]); }
  openCreateModal(): void { this.createError = ''; this.form = { title: '', description: '', buildingId: this.buildings.length === 1 ? this.buildings[0].id : null, unitId: null, commonAreaLocation: '', issueTypeId: null, priorityId: null }; this.photos = []; this.clearPreviews(); this.showCreate = true; if (this.form.buildingId) this.loadUnits(); }
  closeCreateModal(): void { if (!this.creating) { this.showCreate = false; this.clearPreviews(); } }
  loadUnits(): void { this.form.unitId = null; this.units = []; if (this.form.buildingId) this.service.getUnits(this.form.buildingId).subscribe({ next: value => { this.units = value; this.cdr.markForCheck(); }, error: () => { this.createError = 'Units could not be loaded.'; this.cdr.markForCheck(); } }); }
  selectFiles(event: Event): void { const input = event.target as HTMLInputElement; const selected = Array.from(input.files ?? []); const validTypes = ['image/jpeg', 'image/png', 'image/webp']; if (selected.length > 5 || selected.some(file => file.size > 5 * 1024 * 1024 || !validTypes.includes(file.type))) { this.createError = 'Choose up to 5 JPG, PNG or WebP images, no larger than 5 MB each.'; input.value = ''; return; } this.clearPreviews(); this.photos = selected; this.previews = selected.map(file => URL.createObjectURL(file)); }
  removePhoto(index: number): void { URL.revokeObjectURL(this.previews[index]); this.previews.splice(index, 1); this.photos.splice(index, 1); }
  submitCreate(): void { const f = this.form; if (!f.title.trim() || f.description.trim().length < 10 || !f.buildingId || (!f.unitId && !f.commonAreaLocation.trim()) || !f.issueTypeId || !f.priorityId) { this.createError = 'Complete all required fields and provide a valid location.'; return; } this.creating = true; this.createError = ''; this.service.createRequest({ title: f.title.trim(), description: f.description.trim(), buildingId: f.buildingId, unitId: f.unitId, commonAreaLocation: f.commonAreaLocation.trim(), issueTypeId: f.issueTypeId, priorityId: f.priorityId, photos: this.photos }).pipe(finalize(() => { this.creating = false; this.cdr.markForCheck(); })).subscribe({ next: result => { this.showCreate = false; this.clearPreviews(); void this.router.navigate(['/requests', result.id]); }, error: error => this.createError = error.error?.detail ?? error.error?.title ?? 'The request could not be created.' }); }
  statusClass(status: string): string { return `status status-${status.toLowerCase()}`; }
  private clearPreviews(): void { this.previews.forEach(url => URL.revokeObjectURL(url)); this.previews = []; }
}
