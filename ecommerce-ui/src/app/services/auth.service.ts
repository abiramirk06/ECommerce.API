
import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import {
  LoginRequest,
  LoginData,
  ApiResponse
} from '../models/auth';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'http://localhost:5099/api/Auth';

  isLoggedIn = signal<boolean>(
    !!localStorage.getItem('token')
  );

  constructor(private http: HttpClient) {}

  login(credentials: LoginRequest): Observable<ApiResponse<LoginData>> {
    return this.http.post<ApiResponse<LoginData>>(
      `${this.apiUrl}/login`,
      credentials
    ).pipe(
      tap(response => {
        localStorage.setItem('token', response.data.token);

        localStorage.setItem(
          'user',
          JSON.stringify(response.data.user)
        );

        this.isLoggedIn.set(true);
      })
    );
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getUser(): LoginData['user'] | null {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');

    this.isLoggedIn.set(false);
  }
}
