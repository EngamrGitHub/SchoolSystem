import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Grade {
  id?: number;
  studentId: number;
  subjectId: number;
  examId: number;
  writtenScore: number;
  practicalScore: number;
  affectsFailure: boolean;
  totalScore?: number;
  status?: string;
}

@Injectable({
  providedIn: 'root'
})
export class GradeService {
  private apiUrl = `${environment.apiUrl}/grades`;

  constructor(private http: HttpClient) { }

  getGrades(): Observable<Grade[]> {
    return this.http.get<Grade[]>(this.apiUrl);
  }

  saveGrades(grades: Grade[]): Observable<any> {
    // We can either send one by one or create a bulk endpoint. 
    // For now, let's assume we send them individually or we can add a bulk endpoint.
    // Given the current GradesController, let's just do individual posts for now 
    // or better, I should add a bulk endpoint to the backend.
    return this.http.post(`${this.apiUrl}/bulk`, grades);
  }

  getStudentGrades(studentId: number): Observable<Grade[]> {
    return this.http.get<Grade[]>(`${this.apiUrl}/student/${studentId}`);
  }
}
