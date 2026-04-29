import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

export interface ExamResult {
  studentName: string;
  subjectName: string;
  score: number;
  status: string;
}

export interface SeatNumber {
  studentName: string;
  grade: string;
  seatNumber: string;
  committee: string;
}

@Injectable({
  providedIn: 'root'
})
export class ReportsService {
  private apiUrl = `${environment.apiUrl}/reports`;

  constructor(private http: HttpClient) { }

  getExamResults(): Observable<ExamResult[]> {
    return this.http.get<ExamResult[]>(`${this.apiUrl}/exam-results`);
  }

  getExamResultsPdf(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/exam-results/pdf`, { responseType: 'blob' });
  }

  getSeatNumbers(): Observable<SeatNumber[]> {
    return this.http.get<SeatNumber[]>(`${this.apiUrl}/seat-numbers`);
  }

  getSeatNumbersPdf(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/seat-numbers/pdf`, { responseType: 'blob' });
  }

  getCommitteesPdf(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/committees/pdf`, { responseType: 'blob' });
  }

  getCommitteePdf(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/committees/${id}/pdf`, { responseType: 'blob' });
  }
}
