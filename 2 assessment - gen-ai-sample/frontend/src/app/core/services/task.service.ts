import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Task, TaskPayload } from '../models/task.model';

/** Thin wrapper over the /api/tasks endpoints. */
@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/tasks';

  list(userId: number): Observable<Task[]> {
    return this.http.get<Task[]>(this.baseUrl, {
      params: new HttpParams().set('userId', userId),
    });
  }

  getById(id: number): Observable<Task> {
    return this.http.get<Task>(`${this.baseUrl}/${id}`);
  }

  create(userId: number, payload: TaskPayload): Observable<Task> {
    return this.http.post<Task>(this.baseUrl, payload, {
      params: new HttpParams().set('userId', userId),
    });
  }

  update(id: number, payload: TaskPayload): Observable<Task> {
    return this.http.put<Task>(`${this.baseUrl}/${id}`, payload);
  }

  finish(id: number): Observable<Task> {
    return this.http.patch<Task>(`${this.baseUrl}/${id}/finish`, {});
  }

  remove(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
