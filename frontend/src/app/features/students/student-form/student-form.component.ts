import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { StudentService } from '../../../core/services/student.service';
import { ParentService } from '../../../core/services/parent.service';
import { ClassService } from '../../../core/services/class.service';
import { Class } from '../../../core/models/class.model';
import { StageService, StageInfo } from '../../../core/services/stage.service';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, TranslateModule],
  templateUrl: './student-form.component.html',
  styleUrl: './student-form.component.css'
})
export class StudentFormComponent implements OnInit {
  studentForm: FormGroup;
  isEditMode = false;
  studentId: number | null = null;
  isSubmitting = false;
  
  parents: any[] = [];
  stages: StageInfo[] = [];
  classes: Class[] = [];
  filteredClasses: Class[] = [];
  sections: any[] = [];

  constructor(
    private fb: FormBuilder,
    private studentService: StudentService,
    private parentService: ParentService,
    private classService: ClassService,
    private stageService: StageService,
    private http: HttpClient,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.studentForm = this.fb.group({
      name: ['', Validators.required],
      nationalId: ['', Validators.required],
      phone: [''],
      address: [''],
      birthDate: ['', Validators.required],
      gender: ['', Validators.required],
      nationality: ['', Validators.required],
      religion: ['Muslim', Validators.required],
      parentId: [null],
      discount: [0, [Validators.min(0), Validators.max(100)]],
      paymentMethod: ['Cash'],
      stageId: [null, Validators.required],
      classId: [null, Validators.required],
      sectionId: [null, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadParents();
    this.loadClasses();
    this.loadStages();

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.studentId = +idParam;
      this.loadStudent();
    }
  }

  loadParents(): void {
    this.parentService.getParents().subscribe({
      next: (data) => this.parents = data,
      error: (err) => console.error('Error loading parents', err)
    });
  }

  loadStages(): void {
    this.stageService.getStages().subscribe(data => this.stages = data);
  }

  loadClasses(): void {
    this.classService.getClasses().subscribe({
      next: (data) => this.classes = data,
      error: (err) => console.error('Error loading classes', err)
    });
  }

  onStageChange(): void {
    const stageId = this.studentForm.get('stageId')?.value;
    this.filteredClasses = this.classes.filter(c => c.stageId == stageId);
    this.studentForm.get('classId')?.setValue(null);
    this.sections = [];
  }

  onClassChange(): void {
    const classId = this.studentForm.get('classId')?.value;
    if (classId) {
      this.http.get<any[]>(`${environment.apiUrl}/sections`).subscribe(data => {
        this.sections = data.filter(s => s.classId == classId);
      });
    } else {
      this.sections = [];
    }
    this.studentForm.get('sectionId')?.setValue(null);
  }

  loadStudent(): void {
    if (this.studentId) {
      this.studentService.getStudent(this.studentId).subscribe({
        next: (student) => {
          this.studentForm.patchValue({
            name: student.name,
            nationalId: student.nationalId,
            phone: student.phone,
            address: student.address,
            birthDate: student.birthDate ? new Date(student.birthDate).toISOString().split('T')[0] : '',
            gender: student.gender,
            nationality: student.nationality,
            religion: student.religion,
            parentId: student.parentId,
            discount: student.discount,
            paymentMethod: student.paymentMethod
          });
        },
        error: (err) => console.error('Error loading student', err)
      });
    }
  }

  onSubmit(): void {
    if (this.studentForm.invalid) {
      this.studentForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const studentData = this.studentForm.value;

    if (this.isEditMode && this.studentId) {
      this.studentService.updateStudent(this.studentId, studentData).subscribe({
        next: () => {
          alert('تم تعديل بيانات الطالب بنجاح');
          this.router.navigate(['/students']);
        },
        error: (err) => {
          console.error('Error updating student', err);
          this.isSubmitting = false;
        }
      });
    } else {
      this.studentService.createStudent(studentData).subscribe({
        next: () => {
          alert('تم تسجيل الطالب بنجاح');
          this.router.navigate(['/students']);
        },
        error: (err) => {
          console.error('Error creating student', err);
          this.isSubmitting = false;
        }
      });
    }
  }
}
