import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { StudentService } from '../../../core/services/student.service';
import { Student } from '../../../core/models/student.model';

import { environment } from '../../../../environments/environment';

import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule, FormsModule],
  templateUrl: './student-list.component.html'
})
export class StudentListComponent implements OnInit {
  students: Student[] = [];
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 5;

  constructor(private studentService: StudentService) {}

  get filteredStudents(): Student[] {
    return this.students.filter(student => 
      student.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      student.nationalId.includes(this.searchTerm)
    );
  }

  get paginatedStudents(): Student[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    return this.filteredStudents.slice(startIndex, startIndex + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.filteredStudents.length / this.pageSize);
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }

  setPage(page: number): void {
    this.currentPage = page;
  }

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.studentService.getStudents().subscribe({
      next: (data) => {
        this.students = data;
      },
      error: (err) => {
        console.error('Error fetching students', err);
      }
    });
  }

  deleteStudent(id: number): void {
    if(confirm('Are you sure you want to delete this student?')) {
      this.studentService.deleteStudent(id).subscribe({
        next: () => {
          this.students = this.students.filter(s => s.id !== id);
          alert('تم حذف الطالب بنجاح');
        },
        error: (err) => {
          console.error('Error deleting student', err);
        }
      });
    }
  }

  getCertificateUrl(id: number): string {
    return `${environment.apiUrl}/reports/student-certificate/${id}`;
  }
}
