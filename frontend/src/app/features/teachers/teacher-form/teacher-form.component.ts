import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { TeacherService } from '../../../core/services/teacher.service';

@Component({
  selector: 'app-teacher-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, TranslateModule],
  templateUrl: './teacher-form.component.html',
  styleUrl: './teacher-form.component.css'
})
export class TeacherFormComponent implements OnInit {
  teacherForm: FormGroup;
  isEditMode = false;
  teacherId: number | null = null;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private teacherService: TeacherService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.teacherForm = this.fb.group({
      fullName: ['', Validators.required],
      specialization: ['', Validators.required],
      phone: ['', Validators.required],
      email: ['', [Validators.email]],
      degree: [''],
      hireDate: [new Date().toISOString().split('T')[0], Validators.required]
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.teacherId = +idParam;
      this.loadTeacher();
    }
  }

  loadTeacher(): void {
    if (this.teacherId) {
      this.teacherService.getTeacher(this.teacherId).subscribe({
        next: (teacher) => {
          this.teacherForm.patchValue({
            fullName: teacher.fullName,
            specialization: teacher.specialization,
            phone: teacher.phone,
            email: teacher.email,
            degree: teacher.degree,
            hireDate: teacher.hireDate ? new Date(teacher.hireDate).toISOString().split('T')[0] : ''
          });
        },
        error: (err) => console.error('Error loading teacher', err)
      });
    }
  }

  onSubmit(): void {
    if (this.teacherForm.invalid) {
      this.teacherForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const teacherData = this.teacherForm.value;

    if (this.isEditMode && this.teacherId) {
      this.teacherService.updateTeacher(this.teacherId, teacherData).subscribe({
        next: () => {
          alert('تم تعديل بيانات المعلم بنجاح');
          this.router.navigate(['/teachers']);
        },
        error: (err) => {
          console.error('Error updating teacher', err);
          this.isSubmitting = false;
        }
      });
    } else {
      this.teacherService.createTeacher(teacherData).subscribe({
        next: () => {
          alert('تم إضافة المعلم بنجاح');
          this.router.navigate(['/teachers']);
        },
        error: (err) => {
          console.error('Error creating teacher', err);
          this.isSubmitting = false;
        }
      });
    }
  }
}
