import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SectionService, Section } from '../../../core/services/section.service';
import { ClassService } from '../../../core/services/class.service';
import { Class } from '../../../core/models/class.model';

@Component({
  selector: 'app-section-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './section-list.component.html'
})
export class SectionListComponent implements OnInit {
  sections: Section[] = [];
  classes: Class[] = [];
  sectionForm: FormGroup;
  isSubmitting = false;

  constructor(
    private sectionService: SectionService,
    private classService: ClassService,
    private fb: FormBuilder
  ) {
    this.sectionForm = this.fb.group({
      sectionName: ['', Validators.required],
      gradeCount: [30, [Validators.required, Validators.min(1)]],
      classId: [null, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadSections();
    this.loadClasses();
  }

  loadSections(): void {
    this.sectionService.getSections().subscribe(data => this.sections = data);
  }

  loadClasses(): void {
    this.classService.getClasses().subscribe(data => this.classes = data);
  }

  addSection(): void {
    if (this.sectionForm.valid) {
      this.isSubmitting = true;
      this.sectionService.createSection(this.sectionForm.value).subscribe({
        next: () => {
          alert('تم إضافة الفصل (القاعة) بنجاح');
          this.loadSections();
          this.sectionForm.reset({ gradeCount: 30 });
          this.isSubmitting = false;
        },
        error: (err) => {
          console.error(err);
          this.isSubmitting = false;
        }
      });
    }
  }

  deleteSection(id: number): void {
    if (confirm('هل أنت متأكد من حذف هذا الفصل؟')) {
      this.sectionService.deleteSection(id).subscribe(() => {
        alert('تم الحذف بنجاح');
        this.loadSections();
      });
    }
  }

  getClassName(classId: number): string {
    return this.classes.find(c => c.id === classId)?.className || 'N/A';
  }
}
