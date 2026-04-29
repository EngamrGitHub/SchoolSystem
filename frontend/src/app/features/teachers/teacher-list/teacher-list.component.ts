import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { TeacherService } from '../../../core/services/teacher.service';
import { Teacher } from '../../../core/models/teacher.model';

import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-teacher-list',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule, FormsModule],
  templateUrl: './teacher-list.component.html',
  styleUrl: './teacher-list.component.css'
})
export class TeacherListComponent implements OnInit {
  teachers: Teacher[] = [];
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 5;

  constructor(private teacherService: TeacherService) {}

  get filteredTeachers(): Teacher[] {
    return this.teachers.filter(teacher => 
      teacher.fullName.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      teacher.specialization.toLowerCase().includes(this.searchTerm.toLowerCase())
    );
  }

  get paginatedTeachers(): Teacher[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    return this.filteredTeachers.slice(startIndex, startIndex + this.pageSize);
  }

  get totalPages(): number {
    return Math.ceil(this.filteredTeachers.length / this.pageSize);
  }

  get pages(): number[] {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }

  setPage(page: number): void {
    this.currentPage = page;
  }

  ngOnInit(): void {
    this.loadTeachers();
  }

  loadTeachers(): void {
    this.teacherService.getTeachers().subscribe({
      next: (data) => this.teachers = data,
      error: (err) => console.error('Error loading teachers', err)
    });
  }

  deleteTeacher(id: number): void {
    if (confirm('Are you sure you want to delete this teacher?')) {
      this.teacherService.deleteTeacher(id).subscribe({
        next: () => this.loadTeachers(),
        error: (err) => console.error('Error deleting teacher', err)
      });
    }
  }
}
