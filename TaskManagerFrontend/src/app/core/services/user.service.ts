import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base';
import { Observable } from 'rxjs';
import { GetUsersResponseDto } from '../../shared/models/user.models';

@Injectable({ providedIn: 'root' })
export class UserService {
  constructor(private http: HttpClient) { }

  list(page = 1, pageSize = 10, queryTerm = null): Observable<GetUsersResponseDto> {
    const params = new HttpParams()
      .set('pageNumber', String(page))
      .set('pageSize', String(pageSize));

    if (queryTerm) {
      params.set('queryTerm', queryTerm);
    }

    return this.http.get<GetUsersResponseDto>(`${API_BASE_URL}/api/users`, { params });
  }
}