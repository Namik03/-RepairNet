import { HttpParams } from '@angular/common/http';
// Builds query parameters from an object and skips empty values,
// e.g. { page: 1, search: '', roleId: null } -> "?page=1"
export function toHttpParams(values: object): HttpParams {
let params = new HttpParams();
for (const [key, value] of Object.entries(values)) {
if (value !== null && value !== undefined && value !== '') {
params = params.set(key, String(value));
}
}
return params;
}