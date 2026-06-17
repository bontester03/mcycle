import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  Cycle, CreateCycleRequest, DailyLog, DailyLogRequest, UpdateCycleRequest
} from '../models/cycle.models';

@Injectable({ providedIn: 'root' })
export class CycleService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/cycles`;
  private readonly logsBase = `${environment.apiBaseUrl}/logs`;

  getCycles(): Observable<Cycle[]> {
    return this.http.get<Cycle[]>(this.base);
  }

  getCycle(id: string): Observable<Cycle> {
    return this.http.get<Cycle>(`${this.base}/${id}`);
  }

  createCycle(request: CreateCycleRequest): Observable<Cycle> {
    return this.http.post<Cycle>(this.base, request);
  }

  updateCycle(id: string, request: UpdateCycleRequest): Observable<Cycle> {
    return this.http.put<Cycle>(`${this.base}/${id}`, request);
  }

  deleteCycle(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  addLog(cycleId: string, request: DailyLogRequest): Observable<DailyLog> {
    return this.http.post<DailyLog>(`${this.base}/${cycleId}/logs`, request);
  }

  updateLog(logId: string, request: DailyLogRequest): Observable<DailyLog> {
    return this.http.put<DailyLog>(`${this.logsBase}/${logId}`, request);
  }

  deleteLog(logId: string): Observable<void> {
    return this.http.delete<void>(`${this.logsBase}/${logId}`);
  }
}
