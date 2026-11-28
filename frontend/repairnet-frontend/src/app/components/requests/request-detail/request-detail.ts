import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize, Observable } from 'rxjs';
import { ContractorWorker, Material, RequestAttachment, RequestsListModel } from '../../../models/request-list.model';
import { AuthService } from '../../../services/auth.service';
import { RequestsListService } from '../../../services/requests.service';

@Component({ selector: 'app-request-detail', standalone: true, imports: [CommonModule, FormsModule], templateUrl: './request-detail.html', styleUrl: './request-detail.scss' })
export class RequestDetailComponent implements OnInit, OnDestroy {
  request?: RequestsListModel; loading = true; error = ''; action = ''; actionError = ''; imageUrls = new Map<number, string>();
  comment = ''; commentPhotos: File[] = []; score = 0; feedback = '';
  editing = false; edit = { title: '', description: '', issueTypeId: 0, priorityId: 0 };
  workers: ContractorWorker[] = []; assignment = { workerId: 0, notes: '', plannedStart: '', plannedEnd: '' };
  rejectionNote = ''; work = { description: '', contractorNotes: '', materials: [] as Material[] }; repairPhotos: File[] = [];
  readonly stars = [1, 2, 3, 4, 5];
  constructor(private route: ActivatedRoute, private service: RequestsListService, public auth: AuthService, private router: Router, private cdr: ChangeDetectorRef) {}
  ngOnInit(): void { this.load(); if (this.auth.hasRole('Manager', 'Administrator')) this.service.getWorkers().subscribe({ next: workers => { this.workers = workers; this.cdr.markForCheck(); }, error: () => { this.actionError = 'Contractor workers could not be loaded.'; this.cdr.markForCheck(); } }); }
  ngOnDestroy(): void { this.imageUrls.forEach(url => URL.revokeObjectURL(url)); }
  load(): void { const id = Number(this.route.snapshot.paramMap.get('id')); this.loading = true; this.error = ''; this.service.getRequest(id).pipe(finalize(() => { this.loading = false; this.cdr.markForCheck(); })).subscribe({ next: request => { this.request = request; this.edit = { title: request.title, description: request.description, issueTypeId: request.issueTypeId, priorityId: request.priorityId }; this.work = { description: request.workOrder?.description ?? '', contractorNotes: request.workOrder?.contractorNotes ?? '', materials: request.workOrder?.materials.map(m => ({ ...m })) ?? [] }; this.loadImages(request); }, error: () => this.error = 'This request was not found or you are not authorized to view it.' }); }
  postComment(): void { if (!this.request || !this.comment.trim()) return; this.perform('comment', this.service.addComment(this.request.id, this.comment.trim(), this.commentPhotos), () => { this.comment = ''; this.commentPhotos = []; }); }
  rate(): void { if (!this.request || this.score < 1) { this.actionError = 'Choose a rating from 1 to 5.'; return; } this.perform('rating', this.service.rate(this.request.id, this.score, this.feedback), () => undefined); }
  saveEdit(): void { if (!this.request) return; this.perform('edit', this.service.updateRequest(this.request.id, this.edit), () => this.editing = false); }
  assign(): void { if (!this.request || !this.assignment.workerId) { this.actionError = 'Select a contractor worker.'; return; } this.perform('assign', this.service.assign(this.request.id, this.assignment.workerId, this.assignment.notes, this.assignment.plannedStart, this.assignment.plannedEnd)); }
  rejectRequest(): void { if (this.request) this.perform('rejectRequest', this.service.rejectRequest(this.request.id, this.assignment.notes)); }
  accept(): void { if (this.request?.assignment) this.perform('accept', this.service.accept(this.request.assignment.id)); }
  reject(): void { if (this.request?.assignment) this.perform('reject', this.service.reject(this.request.assignment.id, this.rejectionNote), () => { void this.router.navigate(['/contractor/assignments']); }, false); }
  start(): void { if (this.request?.assignment) this.perform('start', this.service.start(this.request.assignment.id)); }
  saveWork(): void { if (this.request?.assignment) this.perform('work', this.service.updateWorkOrder(this.request.assignment.id, { description: this.work.description, contractorNotes: this.work.contractorNotes, materials: this.work.materials })); }
  resolve(): void { if (!this.request?.assignment || this.work.description.trim().length < 10) { this.actionError = 'Add a repair description of at least 10 characters.'; return; } this.perform('resolve', this.service.resolve(this.request.assignment.id, { description: this.work.description, contractorNotes: this.work.contractorNotes, materials: this.work.materials, photos: this.repairPhotos })); }
  addMaterial(): void { this.work.materials.push({ name: '', quantity: 1, unit: 'piece', unitPrice: null }); }
  removeMaterial(index: number): void { this.work.materials.splice(index, 1); }
  selectCommentPhotos(event: Event): void { const files = this.validPhotos(event); if (files) this.commentPhotos = files; }
  selectRepairPhotos(event: Event): void { const files = this.validPhotos(event); if (files) this.repairPhotos = files; }
  imageUrl(attachment: RequestAttachment): string { return this.imageUrls.get(attachment.id) ?? ''; }
  statusClass(status: string): string { return `status status-${status.toLowerCase()}`; }
  private perform(name: string, operation: Observable<void>, after?: () => void, reload = true): void { if (this.action) return; this.action = name; this.actionError = ''; operation.pipe(finalize(() => { this.action = ''; this.cdr.markForCheck(); })).subscribe({ next: () => { after?.(); if (reload) this.load(); }, error: error => this.actionError = error.error?.detail ?? error.error?.title ?? 'The action could not be completed.' }); }
  private loadImages(request: RequestsListModel): void { this.imageUrls.forEach(url => URL.revokeObjectURL(url)); this.imageUrls.clear(); const attachments = [...(request.attachments ?? []), ...(request.comments ?? []).flatMap(c => c.attachments)]; attachments.forEach(attachment => this.service.getAttachment(attachment.id).subscribe({ next: blob => { this.imageUrls.set(attachment.id, URL.createObjectURL(blob)); this.cdr.markForCheck(); }, error: () => undefined })); }
  private validPhotos(event: Event): File[] | null { const input = event.target as HTMLInputElement; const files = Array.from(input.files ?? []); const types = ['image/jpeg', 'image/png', 'image/webp']; if (files.length > 5 || files.some(file => file.size > 5 * 1024 * 1024 || !types.includes(file.type))) { this.actionError = 'Choose up to 5 JPG, PNG or WebP images, no larger than 5 MB each.'; input.value = ''; return null; } this.actionError = ''; return files; }
}
