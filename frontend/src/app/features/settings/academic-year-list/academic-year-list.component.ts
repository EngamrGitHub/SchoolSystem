import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AcademicYearService, AcademicYear } from '../../../core/services/academic-year.service';

@Component({
  selector: 'app-academic-year-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './academic-year-list.component.html'
})
export class AcademicYearListComponent implements OnInit {
  years: AcademicYear[] = [];
  yearForm: FormGroup;
  isSubmitting = false;

  constructor(private yearService: AcademicYearService, private fb: FormBuilder) {
    this.yearForm = this.fb.group({
      yearLabel: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadYears();
  }

  loadYears(): void {
    this.yearService.getYears().subscribe(data => this.years = data);
  }

  addYear(): void {
    if (this.yearForm.valid) {
      this.isSubmitting = true;
      this.yearService.createYear(this.yearForm.value).subscribe({
        next: () => {
          alert('تم إضافة العام الدراسي بنجاح');
          this.loadYears();
          this.yearForm.reset();
          this.isSubmitting = false;
        },
        error: (err) => {
          console.error(err);
          this.isSubmitting = false;
        }
      });
    }
  }

  deleteYear(id: number): void {
    if (confirm('هل أنت متأكد من حذف هذا العام الدراسي؟')) {
      this.yearService.deleteYear(id).subscribe(() => {
        alert('تم الحذف بنجاح');
        this.loadYears();
      });
    }
  }
}
