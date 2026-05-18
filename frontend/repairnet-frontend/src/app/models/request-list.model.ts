export interface RequestsListModel{
  id: number;
  title: string;
  description: string;
  createdAt: string; 
  buildingId: number;
  buildingName: string;
  statusId: number;
  statusName: string;
  unitNumber: string;
  createdByName: string;
  issueTypeName: string;
  priorityName: string;
}
export interface RequestStatus {
  id: number;
  name: string;
}
export interface LookupItem {
  id: number;
  name: string;
}
export interface CreateRequestModel {
  title: string;
  description: string;
  buildingId: number;
  unitId: number;
  statusId: number;
  priorityId: number;
  issueTypeId: number;
  createdById: number;
}