import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { StageService, StageInfo, StageDetails, StageStudent } from '../../../core/services/stage.service';
import { GradeService, Grade } from '../../../core/services/grade.service';

@Component({
  selector: 'app-stage-list',
  standalone: true,
  imports: [CommonModule, TranslateModule, ReactiveFormsModule],
  templateUrl: './stage-list.component.html',
  styleUrl: './stage-list.component.css'
})
export class StageListComponent implements OnInit {
  stages: StageInfo[] = [];
  stageDetails: StageDetails | null = null;
  showDetailsModal = false;
  isLoading = false;
  selectedStudentId: number | null = null;

  // Grade Entry
  showGradeModal = false;
  selectedStudent: StageStudent | null = null;
  gradeForm: FormGroup;
  isSaving = false;

  constructor(
    private stageService: StageService,
    private gradeService: GradeService,
    private fb: FormBuilder
  ) {
    this.gradeForm = this.fb.group({
      grades: this.fb.array([])
    });
  }

  get gradesArray(): FormArray {
    return this.gradeForm.get('grades') as FormArray;
  }

  ngOnInit(): void {
    this.stageService.getStages().subscribe(data => this.stages = data);
  }

  openDetails(stage: StageInfo): void {
    this.isLoading = true;
    this.showDetailsModal = true;
    this.selectedStudentId = null;
    this.refreshDetails(stage.id);
  }

  refreshDetails(stageId: number): void {
    this.stageService.getStageDetails(stageId).subscribe({
      next: (data) => {
        this.stageDetails = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error fetching stage details', err);
        this.isLoading = false;
      }
    });
  }

  closeDetails(): void {
    this.showDetailsModal = false;
    this.stageDetails = null;
    this.selectedStudentId = null;
  }

  toggleStudentGrades(studentId: number): void {
    this.selectedStudentId = this.selectedStudentId === studentId ? null : studentId;
  }

  // Grade Entry Methods
  openGradeEntry(student: StageStudent): void {
    this.selectedStudent = student;
    this.showGradeModal = true;
    this.gradesArray.clear();

    if (this.stageDetails) {
      this.stageDetails.subjects.forEach(subject => {
        const existingGrade = student.grades.find(g => g.subjectName === subject.subjectName);
        this.gradesArray.push(this.fb.group({
          subjectId: [subject.id],
          subjectName: [subject.subjectName],
          writtenScore: [existingGrade?.writtenScore || 0, [Validators.required, Validators.min(0)]],
          practicalScore: [existingGrade?.practicalScore || 0, [Validators.required, Validators.min(0)]],
          affectsFailure: [true]
        }));
      });
    }
  }

  closeGradeModal(): void {
    this.showGradeModal = false;
    this.selectedStudent = null;
  }

  saveGrades(): void {
    if (this.gradeForm.valid && this.selectedStudent && this.stageDetails) {
      this.isSaving = true;
      const grades: Grade[] = this.gradeForm.value.grades.map((g: any) => ({
        studentId: this.selectedStudent!.id,
        subjectId: g.subjectId,
        examId: 1, // Defaulting to Final Exam for now
        writtenScore: g.writtenScore,
        practicalScore: g.practicalScore,
        affectsFailure: g.affectsFailure
      }));

      this.gradeService.saveGrades(grades).subscribe({
        next: () => {
          this.isSaving = false;
          this.closeGradeModal();
          this.refreshDetails(this.stageDetails!.id);
        },
        error: (err) => {
          console.error('Error saving grades', err);
          this.isSaving = false;
        }
      });
    }
  }

  getStatusClass(status: string): string {
    return status === 'ناجح' ? 'badge-success' : 'badge-danger';
  }

  getAverageClass(avg: number): string {
    if (avg >= 85) return 'avg-excellent';
    if (avg >= 65) return 'avg-good';
    if (avg >= 50) return 'avg-pass';
    return 'avg-fail';
  }
}
