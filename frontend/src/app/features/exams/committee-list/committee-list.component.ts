import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { CommitteeService, ExamCommittee } from '../../../core/services/committee.service';
import { ReportsService } from '../../../core/services/reports.service';
import { StudentService } from '../../../core/services/student.service';
import { TeacherService } from '../../../core/services/teacher.service';
import { Student } from '../../../core/models/student.model';
import { Teacher } from '../../../core/models/teacher.model';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-committee-list',
  standalone: true,
  imports: [CommonModule, TranslateModule, ReactiveFormsModule],
  templateUrl: './committee-list.component.html'
})
export class CommitteeListComponent implements OnInit {
  committees: ExamCommittee[] = [];
  allStudents: Student[] = [];
  allTeachers: Teacher[] = [];
  committeeForm: FormGroup;
  studentAssignmentForm: FormGroup;
  isSubmitting = false;
  selectedCommittee: ExamCommittee | null = null;
  showAddStudentModal = false;

  constructor(
    private committeeService: CommitteeService,
    private reportsService: ReportsService,
    private studentService: StudentService,
    private teacherService: TeacherService,
    private fb: FormBuilder,
    private http: HttpClient
  ) {
    this.committeeForm = this.fb.group({
      name: ['', Validators.required],
      roomNumber: ['', Validators.required],
      capacity: [30, [Validators.required, Validators.min(1)]],
      supervisorId: [null],
      supervisor2Id: [null]
    });

    this.studentAssignmentForm = this.fb.group({
      studentId: ['', Validators.required],
      seatNumber: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadCommittees();
    this.loadStudents();
    this.loadTeachers();
  }

  loadTeachers(): void {
    this.teacherService.getTeachers().subscribe(data => this.allTeachers = data);
  }

  loadStudents(): void {
    this.studentService.getStudents().subscribe(data => this.allStudents = data);
  }

  loadCommittees(): void {
    this.committeeService.getCommittees().subscribe(data => this.committees = data);
  }

  addCommittee(): void {
    if (this.committeeForm.valid) {
      this.isSubmitting = true;
      const val = this.committeeForm.value;
      const payload = {
        ...val,
        supervisorId: val.supervisorId ? Number(val.supervisorId) : null,
        supervisor2Id: val.supervisor2Id ? Number(val.supervisor2Id) : null
      };
      
      this.http.post(`${environment.apiUrl}/examcommittees`, payload).subscribe({
        next: () => {
          this.loadCommittees();
          this.committeeForm.reset({ capacity: 30, supervisorId: null, supervisor2Id: null });
          this.isSubmitting = false;
        },
        error: (err) => {
          console.error(err);
          this.isSubmitting = false;
        }
      });
    }
  }

  downloadAllCommitteesPdf(): void {
    this.reportsService.getCommitteesPdf().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'AllCommittees.pdf';
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => console.error('Error downloading PDF', err)
    });
  }

  downloadCommitteePdf(committee: ExamCommittee): void {
    this.reportsService.getCommitteePdf(committee.id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `Committee_${committee.name}.pdf`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => console.error('Error downloading PDF', err)
    });
  }

  openAddStudentModal(committee: ExamCommittee): void {
    this.selectedCommittee = committee;
    this.showAddStudentModal = true;
    this.studentAssignmentForm.reset();
  }

  closeModal(): void {
    this.showAddStudentModal = false;
    this.selectedCommittee = null;
  }

  assignStudent(): void {
    if (this.studentAssignmentForm.valid && this.selectedCommittee) {
      this.isSubmitting = true;
      const assignment = {
        studentId: Number(this.studentAssignmentForm.value.studentId),
        seatNumber: this.studentAssignmentForm.value.seatNumber
      };

      this.committeeService.addStudentsToCommittee(this.selectedCommittee.id, [assignment]).subscribe({
        next: () => {
          this.loadCommittees();
          this.isSubmitting = false;
          this.closeModal();
        },
        error: (err) => {
          console.error(err);
          this.isSubmitting = false;
        }
      });
    }
  }

  getTotalCount(type: 'muslim' | 'christian'): number {
    return this.committees.reduce((acc, c) => acc + (type === 'muslim' ? c.muslimCount : c.christianCount), 0);
  }
}
