import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ExamCommittee {
  id: number;
  name: string;
  roomNumber: string;
  capacity: number;
  supervisorName: string;
  supervisorId?: number;
  supervisor2Name: string;
  supervisor2Id?: number;
  studentCount: number;
  muslimCount: number;
  christianCount: number;
  seatNumberRange: string;
}

@Injectable({
  providedIn: 'root'
})
export class CommitteeService {
  private apiUrl = `${environment.apiUrl}/examcommittees`;

  constructor(private http: HttpClient) { }

  getCommittees(): Observable<ExamCommittee[]> {
    return this.http.get<ExamCommittee[]>(this.apiUrl);
  }

  addStudentsToCommittee(committeeId: number, students: { studentId: number, seatNumber: string }[]): Observable<any> {
    return this.http.post(`${this.apiUrl}/${committeeId}/add-students`, { students });
  }

  getCommitteePdfUrl(committeeId: number): string {
    return `${environment.apiUrl}/reports/committees/${committeeId}/pdf`;
  }
}
