import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { ParentService } from '../../../core/services/parent.service';

@Component({
  selector: 'app-parent-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, TranslateModule],
  templateUrl: './parent-form.component.html',
  styleUrl: './parent-form.component.css'
})
export class ParentFormComponent implements OnInit {
  parentForm: FormGroup;
  isEditMode = false;
  parentId: number | null = null;
  isSubmitting = false;

  constructor(
    private fb: FormBuilder,
    private parentService: ParentService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.parentForm = this.fb.group({
      fullName: ['', Validators.required],
      phone: ['', Validators.required],
      email: ['', [Validators.email]],
      job: [''],
      nationalId: ['', [Validators.required, Validators.minLength(14), Validators.maxLength(14)]]
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.parentId = +idParam;
      this.loadParent();
    }
  }

  loadParent(): void {
    if (this.parentId) {
      this.parentService.getParent(this.parentId).subscribe({
        next: (parent) => {
          this.parentForm.patchValue(parent);
        },
        error: (err) => console.error('Error loading parent', err)
      });
    }
  }

  onSubmit(): void {
    if (this.parentForm.invalid) {
      this.parentForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    const parentData = this.parentForm.value;

    if (this.isEditMode && this.parentId) {
      this.parentService.updateParent(this.parentId, parentData).subscribe({
        next: () => {
          alert('تم تعديل بيانات ولي الأمر بنجاح');
          this.router.navigate(['/parents']);
        },
        error: (err) => {
          console.error('Error updating parent', err);
          this.isSubmitting = false;
        }
      });
    } else {
      this.parentService.createParent(parentData).subscribe({
        next: () => {
          alert('تم إضافة ولي الأمر بنجاح');
          this.router.navigate(['/parents']);
        },
        error: (err) => {
          console.error('Error creating parent', err);
          this.isSubmitting = false;
        }
      });
    }
  }
}
