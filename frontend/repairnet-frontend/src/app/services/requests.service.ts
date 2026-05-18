import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { RequestsListModel } from '../models/request-list.model';
import { LookupItem, CreateRequestModel } from '../models/request-list.model';


@Injectable({ providedIn: 'root' })
export class RequestsListService {
  private baseUrl = 'https://localhost:7166/api/MaintenanceRequest';
  private buildingsUrl = 'https://localhost:7166/api/Buildings';
  private statusUrl = 'https://localhost:7166/api/RequestStatusControler';
  private unitsUrl = 'https://localhost:7166/api/Unit';
  private issueTypesUrl = 'https://localhost:7166/api/IssueType';
  private prioritiesUrl = 'https://localhost:7166/api/Priority';


  constructor(private http: HttpClient) {}

  getRequests(buildingId?: number | null, statusId?: number | null): Observable<RequestsListModel[]> {
    let params = new HttpParams();

    if (buildingId != null) params = params.set('buildingId', buildingId);
    if (statusId != null) params = params.set('statusId', statusId);

    return this.http.get<RequestsListModel[]>(this.baseUrl, { params });
  }

  getBuildings() {
    return this.http.get<LookupItem[]>(this.buildingsUrl);
  }

  getStatuses() {
    return this.http.get<LookupItem[]>(this.statusUrl);
  }

  getUnits(buildingId?: number | null) {
    let params = new HttpParams();
    if (buildingId != null) params = params.set('buildingId', buildingId);
    return this.http.get<LookupItem[]>(this.unitsUrl, { params });
  }

  getIssueTypes() {
    return this.http.get<LookupItem[]>(this.issueTypesUrl);
  }

  getPriorities() {
    return this.http.get<LookupItem[]>(this.prioritiesUrl);
  }

  createRequest(body: CreateRequestModel): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, body);
  }
}
