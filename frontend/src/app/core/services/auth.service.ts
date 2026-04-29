import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;

  constructor(private http: HttpClient) { }

  login(username: string, password: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, { username, password })
      .pipe(tap(res => {
        if (res && res.token) {
          localStorage.setItem('token', res.token);
          // Set a default tenant for demo purposes
          localStorage.setItem('tenantId', 'School1');
        }
      }));
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('tenantId');
  }
}
