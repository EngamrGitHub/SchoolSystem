import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../../environments/environment';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-activity-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './activity-form.component.html'
})
export class ActivityFormComponent implements OnInit {
  activityForm: FormGroup;
  students: any[] = [];
  sections: any[] = [];
  years: any[] = [];

  constructor(private fb: FormBuilder, private http: HttpClient, private router: Router) {
    this.activityForm = this.fb.group({
      studentId: [null, Validators.required],
      yearId: [null, Validators.required],
      sectionId: [null, Validators.required],
      cooperative: [0, [Validators.min(0), Validators.max(100)]],
      adminTasks: [0, [Validators.min(0), Validators.max(100)]],
      behavior: ['Excellent']
    });
  }

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.http.get<any[]>(`${environment.apiUrl}/students`).subscribe(data => this.students = data);
    
    this.http.get<any[]>(`${environment.apiUrl}/academicyears`).subscribe(data => {
      this.years = data;
      if (data.length > 0) {
        this.activityForm.patchValue({ yearId: data[0].id });
      }
    });

    this.http.get<any[]>(`${environment.apiUrl}/sections`).subscribe(data => {
      this.sections = data;
      if (data.length > 0) {
        this.activityForm.patchValue({ sectionId: data[0].id });
      }
    });
  }

  onSubmit(): void {
    if (this.activityForm.valid) {
      this.http.post(`${environment.apiUrl}/yearlyactivity`, this.activityForm.value).subscribe({
        next: () => {
          alert('تم حفظ درجات أعمال السنة بنجاح');
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          console.error(err);
          const errorMsg = err.error?.message || err.error || 'حدث خطأ أثناء الحفظ';
          alert(errorMsg);
        }
      });
    } else {
      console.error('Form is invalid', this.activityForm.errors, this.activityForm.value);
      alert('الرجاء التأكد من ملء جميع الحقول المطلوبة (الطالب، السنة، الفصل)');
    }
  }
}
