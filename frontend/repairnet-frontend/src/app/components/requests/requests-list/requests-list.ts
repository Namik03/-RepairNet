import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RequestsListService } from '../../../services/requests.service';
import { RequestsListModel } from '../../../models/request-list.model';
import { finalize } from 'rxjs/operators';
import { ChangeDetectorRef } from '@angular/core';

type LookupItem = { id: number; name: string };


@Component({
  selector: 'app-requests-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './requests-list.html',
  styleUrls: ['./requests-list.scss'],

})
export class RequestsListComponent implements OnInit {

  
  requests: RequestsListModel[] = [];
  filteredRequests: RequestsListModel[] = [];

  buildings: LookupItem[] = [];
  statuses: LookupItem[] = [];

  pagedRequests: RequestsListModel[] = [];

  buildingId?: number | null = null;
  statusId?: number | null = null;
  searchTerm = '';
  loading = false;
  currentPage = 1;
  pageSize = 5;
  totalPages = 0;



  constructor(private service: RequestsListService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    
   setTimeout(() => {
    this.loadRequests();
  });
    this.loadLookups();

   
  }

  loadLookups() {
    this.service.getBuildings().subscribe(b => this.buildings = b);
    this.service.getStatuses().subscribe(s => this.statuses = s);
  }


  loadRequests() {

    
    this.loading = true;

  this.service
    .getRequests(this.buildingId, this.statusId)
    .pipe(
      finalize(() => {
        this.loading = false;
        this.cdr.detectChanges(); 
      })
    )
    .subscribe({
      next: data => {
        this.requests = data;
        this.applyFilter();
        this.cdr.detectChanges(); 
      },
      error: err => {
        console.error(err);
        this.cdr.detectChanges();
      }
    });
}


  applyFilter(){
    const term = this.searchTerm.toLocaleLowerCase();
    this.filteredRequests = this.requests.filter(r => 
      r.title.toLocaleLowerCase().includes(term) ||
      r.unitNumber.toLocaleLowerCase().includes(term)
    );

    this.totalPages = Math.ceil(this.filteredRequests.length / this.pageSize);
    this.currentPage = 1;
    this.updatePagedData();
  }

  updatePagedData() {
    const start = (this.currentPage - 1) * this.pageSize;
    const end = start + this.pageSize;
    this.pagedRequests = this.filteredRequests.slice(start, end);
  }

  changePage(page: number) {
    if(page < 1 || page > this.totalPages) return;
    this.currentPage = page;
    this.updatePagedData();
  }

  statusBadgeClass(status: string){
    return{
      'bg-secondary': status === 'New',
      'bg-warning text-dark': status === 'InProgress',
      'bg-success': status === 'Resolved',
      'bg-danger': status === 'Rejected'
    };
  }

  priorityBadgeClass(priority: string){
    return{
      'bg-danger': priority === 'High',
      'bg-warning': priority === 'Medium',
      'bg-secondary': priority === 'Low'
    };
  }

   view(id: number) {
    console.log('view', id);
  }

  edit(id: number) {
    console.log('edit', id);
  }

  onFilterChange() {
   this.loadRequests();
  }
  
}
