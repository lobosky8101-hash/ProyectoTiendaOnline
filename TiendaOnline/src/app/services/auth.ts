import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

import { LoginRequest } from '../interfaces/login-request';
import { LoginResponse } from '../interfaces/login-response';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private apiUrl = `${environment.apiUrl}/Auth`;

  constructor(private http: HttpClient) {}

  login(data: LoginRequest) {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, data);
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('usuario');
  }

  private getTokenExpirationDate(token: string): Date | null {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));

      if (!payload.exp) return null;

      const date = new Date(0);
      date.setUTCSeconds(payload.exp);

      return date;
    } catch (e) {
      return null;
    }
  }

  isTokenExpired(): boolean {
    const token = localStorage.getItem('token');
    if (!token) return true;

    const expiration = this.getTokenExpirationDate(token);
    if (!expiration) return true;

    return expiration.valueOf() < new Date().valueOf();
  }

  startTokenTimer(router: any) {
    const token = localStorage.getItem('token');
    if (!token) return;

    const expiration = this.getTokenExpirationDate(token);
    if (!expiration) return;

    const timeout = expiration.getTime() - new Date().getTime();

    setTimeout(() => {
      this.logout();
      router.navigate(['/login']);
      alert('Tu sesión expiró');
    }, timeout);
  }
}
