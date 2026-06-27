import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../api-base';
import { LoginUserDto, RegisterUserDto, AuthResponseDto } from '../../shared/models/auth.models';
import { UserDto } from '../../shared/models/user.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private http: HttpClient) {}

  login(dto: LoginUserDto): Observable<AuthResponseDto> {
    return this.http.post<AuthResponseDto>(`${API_BASE_URL}/api/auth/login`, dto);
  }

  register(dto: RegisterUserDto): Observable<AuthResponseDto> {
    return this.http.post<AuthResponseDto>(`${API_BASE_URL}/api/auth/register`, dto);
  }
}