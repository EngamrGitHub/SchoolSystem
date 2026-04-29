import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { StudentService } from '../../../core/services/student.service';
import { ClassService } from '../../../core/services/class.service';
import { TeacherService } from '../../../core/services/teacher.service';

@Component({
  selector: 'app-dashboard-view',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterLink],
  templateUrl: './dashboard-view.component.html',
  styleUrl: './dashboard-view.component.css'
})
export class DashboardViewComponent implements OnInit {
  stats = {
    totalStudents: 0,
    totalTeachers: 0,
    activeClasses: 0,
    reportsGenerated: 320 // Placeholder
  };

  constructor(
    private studentService: StudentService,
    private classService: ClassService,
    private teacherService: TeacherService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.studentService.getStudents().subscribe(data => this.stats.totalStudents = data.length);
    this.classService.getClasses().subscribe(data => this.stats.activeClasses = data.length);
    this.teacherService.getTeachers().subscribe(data => this.stats.totalTeachers = data.length);
  }
}
