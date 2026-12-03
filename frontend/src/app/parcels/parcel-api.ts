import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult, Parcel, ParcelQuery, ParcelRequest } from './parcel.model';

@Injectable({ providedIn: 'root' })
export class ParcelApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/parcels';

  list(query: ParcelQuery): Observable<PagedResult<Parcel>> {
    let params = new HttpParams().set('page', query.page).set('pageSize', query.pageSize);
    if (query.search.trim()) {
      params = params.set('search', query.search.trim());
    }
    if (query.status) {
      params = params.set('status', query.status);
    }
    return this.http.get<PagedResult<Parcel>>(this.baseUrl, { params });
  }

  get(id: number): Observable<Parcel> {
    return this.http.get<Parcel>(`${this.baseUrl}/${id}`);
  }

  create(request: ParcelRequest): Observable<Parcel> {
    return this.http.post<Parcel>(this.baseUrl, request);
  }

  update(id: number, request: ParcelRequest): Observable<Parcel> {
    return this.http.put<Parcel>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}

export function describeError(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      return 'Сервер недоступен';
    }
    return error.error?.detail ?? error.error?.title ?? fallback;
  }
  return fallback;
}
