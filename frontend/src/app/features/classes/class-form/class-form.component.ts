import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ClassService } from '../../../core/services/class.service';

@Component({
  selector: 'app-class-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, TranslateModule],
  templateUrl: './class-form.component.html',
  styleUrl: './class-form.component.css'
})
export class ClassFormComponent implements OnInit {
  classForm: FormGroup;
  isEditMode = false;
  classId: number | null = null;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private classService: ClassService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.classForm = this.fb.group({
      className: ['', Validators.required],
      stageId: [1, Validators.required],
      capacity: [30, Validators.required]
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.classId = +idParam;
      this.loadClass();
    }
  }

  loadClass(): void {
    if (this.classId) {
      this.classService.getClass(this.classId).subscribe({
        next: (cls) => {
          this.classForm.patchValue({
            className: cls.className,
            stageId: cls.stageId,
            capacity: cls.capacity
          });
        },
        error: (err) => console.error('Error loading class', err)
      });
    }
  }

  onSubmit(): void {
    if (this.classForm.invalid) {
      this.classForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const classData = this.classForm.value;

    if (this.isEditMode && this.classId) {
      this.classService.updateClass(this.classId, classData).subscribe({
        next: () => {
          alert('تم تعديل بيانات الفصل بنجاح');
          this.router.navigate(['/classes']);
        },
        error: (err) => {
          console.error('Error updating class', err);
          this.isSubmitting = false;
        }
      });
    } else {
      this.classService.createClass(classData).subscribe({
        next: () => {
          alert('تم إضافة الفصل بنجاح');
          this.router.navigate(['/classes']);
        },
        error: (err) => {
          console.error('Error creating class', err);
          this.isSubmitting = false;
        }
      });
    }
  }
}
