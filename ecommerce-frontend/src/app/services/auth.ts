import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthResponse } from '../models/models';

@Injectable({ providedIn: 'root' })
/**
 * @author alex_smarandache
 */
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) {}

  register(name: string, email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, { name, email, password });
  }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, { email, password });
  }

  saveSession(resp: AuthResponse): void {
    localStorage.setItem('token', resp.token);
    localStorage.setItem('userId', resp.userId.toString());
    localStorage.setItem('userName', resp.name);
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('userId');
    localStorage.removeItem('userName');
  }

  get token(): string | null { return localStorage.getItem('token'); }
  get userId(): number | null {
    const id = localStorage.getItem('userId');
    return id ? +id : null;
  }
  get userName(): string | null { return localStorage.getItem('userName'); }
  get isLoggedIn(): boolean { return !!this.token; }
}
