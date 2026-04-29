import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login/login.component';
import { MainLayoutComponent } from './core/layout/main-layout/main-layout.component';
import { DashboardViewComponent } from './features/dashboard/dashboard-view/dashboard-view.component';
import { StudentListComponent } from './features/students/student-list/student-list.component';
import { StudentFormComponent } from './features/students/student-form/student-form.component';
import { ExamResultsComponent } from './features/exam-results/exam-results.component';
import { SeatNumbersComponent } from './features/seat-numbers/seat-numbers.component';
import { TeacherListComponent } from './features/teachers/teacher-list/teacher-list.component';
import { TeacherFormComponent } from './features/teachers/teacher-form/teacher-form.component';
import { ClassListComponent } from './features/classes/class-list/class-list.component';
import { ClassFormComponent } from './features/classes/class-form/class-form.component';
import { ParentListComponent } from './features/parents/parent-list/parent-list.component';
import { ParentFormComponent } from './features/parents/parent-form/parent-form.component';
import { CommitteeListComponent } from './features/exams/committee-list/committee-list.component';
import { StageListComponent } from './features/stages/stage-list/stage-list.component';
import { ActivityFormComponent } from './features/activities/activity-form/activity-form.component';
import { AcademicYearListComponent } from './features/settings/academic-year-list/academic-year-list.component';
import { SectionListComponent } from './features/classes/section-list/section-list.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { 
    path: '', 
    component: MainLayoutComponent,
    children: [
      { path: 'dashboard', component: DashboardViewComponent },
      { path: 'students', component: StudentListComponent },
      { path: 'students/new', component: StudentFormComponent },
      { path: 'students/edit/:id', component: StudentFormComponent },
      { path: 'teachers', component: TeacherListComponent },
      { path: 'teachers/new', component: TeacherFormComponent },
      { path: 'teachers/edit/:id', component: TeacherFormComponent },
      { path: 'classes', component: ClassListComponent },
      { path: 'classes/new', component: ClassFormComponent },
      { path: 'classes/edit/:id', component: ClassFormComponent },
      { path: 'sections', component: SectionListComponent },
      { path: 'parents', component: ParentListComponent },
      { path: 'parents/new', component: ParentFormComponent },
      { path: 'parents/edit/:id', component: ParentFormComponent },
      { path: 'stages', component: StageListComponent },
      { path: 'academic-years', component: AcademicYearListComponent },
      { path: 'activities/new', component: ActivityFormComponent },
      { path: 'reports/exam-results', component: ExamResultsComponent },
      { path: 'reports/seat-numbers', component: SeatNumbersComponent },
      { path: 'reports/committees', component: CommitteeListComponent },
      { path: 'reports', redirectTo: 'reports/exam-results', pathMatch: 'full' },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  },
  { path: '**', redirectTo: 'login' }
];
