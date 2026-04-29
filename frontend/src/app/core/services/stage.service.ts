import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface StageInfo {
  id: number;
  stageName: string;
  studentCount: number;
  classCount: number;
  subjectCount: number;
}

export interface StudentGrade {
  subjectName: string;
  writtenScore: number;
  practicalScore: number;
  totalScore: number;
  status: string;
}

export interface StageStudent {
  id: number;
  name: string;
  className: string;
  sectionName: string;
  grades: StudentGrade[];
  average: number;
}

export interface StageSubject {
  id: number;
  subjectName: string;
}

export interface StageClass {
  id: number;
  className: string;
  sections: { id: number; sectionName: string }[];
}

export interface StageDetails {
  id: number;
  stageName: string;
  subjects: StageSubject[];
  classes: StageClass[];
  students: StageStudent[];
  totalStudents: number;
  passCount: number;
  failCount: number;
  overallAverage: number;
}

@Injectable({
  providedIn: 'root'
})
export class StageService {
  private apiUrl = `${environment.apiUrl}/stages`;

  constructor(private http: HttpClient) { }

  getStages(): Observable<StageInfo[]> {
    return this.http.get<StageInfo[]>(this.apiUrl);
  }

  getStageDetails(id: number): Observable<StageDetails> {
    return this.http.get<StageDetails>(`${this.apiUrl}/${id}/details`);
  }
}
