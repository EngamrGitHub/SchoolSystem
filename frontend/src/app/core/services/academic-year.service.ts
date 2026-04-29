import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AcademicYear {
  id: number;
  yearLabel: string;
  startDate: string;
  endDate: string;
}

@Injectable({
  providedIn: 'root'
})
export class AcademicYearService {
  private apiUrl = `${environment.apiUrl}/academicyears`;

  constructor(private http: HttpClient) { }

  getYears(): Observable<AcademicYear[]> {
    return this.http.get<AcademicYear[]>(this.apiUrl);
  }

  createYear(year: AcademicYear): Observable<AcademicYear> {
    return this.http.post<AcademicYear>(this.apiUrl, year);
  }

  deleteYear(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
