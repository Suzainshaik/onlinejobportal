import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface AuthResponse {
  token: string;
  refreshToken?: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  role?: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private tokenKey = 'token';

  constructor(private http: HttpClient) {}

  login(username: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>('/api/auth/login', { username, password }).pipe(
      map(data => {
        if (data?.token) {
          localStorage.setItem(this.tokenKey, data.token);
        }
        return data;
      })
    );
  }

  register(payload: RegisterRequest): Observable<any> {
    return this.http.post('/api/auth/register', payload);
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  getRole(): string | null {
    const payload = this.getTokenPayload();
    return payload?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || payload?.['role'] || null;
  }

  getUserId(): string | null {
    const payload = this.getTokenPayload();
    return payload?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/nameidentifier'] || payload?.['nameid'] || payload?.['sub'] || null;
  }

  private getTokenPayload(): any {
    const token = this.getToken();
    if (!token) return null;

    try {
      return JSON.parse(atob(token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')));
    } catch {
      return null;
    }
  }
}
