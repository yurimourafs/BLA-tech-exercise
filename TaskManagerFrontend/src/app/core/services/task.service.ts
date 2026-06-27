import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base';
import { Observable } from 'rxjs';
import {
  GetUserTasksResponseDto,
  CreateUserTaskDto,
  UpdateUserTaskDto,
  UserTaskDto
} from '../../shared/models/task.models';

@Injectable({ providedIn: 'root' })
export class TaskService {
  constructor(private http: HttpClient) { }

  list(page = 1, pageSize = 10, title?: string, from?: string, to?: string): Observable<GetUserTasksResponseDto> {
    let params = new HttpParams()
      .set('pageNumber', String(page))
      .set('pageSize', String(pageSize));

    if (title) { params = params.set('title', title); }
    if (from) { params = params.set('fromDate', from); }
    if (to) { params = params.set('toDate', to); }

    return this.http.get<GetUserTasksResponseDto>(`${API_BASE_URL}/api/usertasks`, { params });
  }

  create(dto: CreateUserTaskDto): Observable<UserTaskDto> {
    return this.http.post<UserTaskDto>(`${API_BASE_URL}/api/usertasks`, dto);
  }

  update(id: string, dto: UpdateUserTaskDto) {
    return this.http.put<UserTaskDto>(`${API_BASE_URL}/api/usertasks/${id}`, dto);
  }

  delete(id: string) {
    return this.http.delete<void>(`${API_BASE_URL}/api/usertasks/${id}`);
  }

  getById(id: string) {
    return this.http.get<UserTaskDto>(`${API_BASE_URL}/api/usertasks/${id}`);
  }
}