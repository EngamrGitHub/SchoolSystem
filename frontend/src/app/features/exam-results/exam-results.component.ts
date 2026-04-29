import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { ReportsService, ExamResult } from '../../core/services/reports.service';

@Component({
  selector: 'app-exam-results',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './exam-results.component.html',
  styleUrl: './exam-results.component.css'
})
export class ExamResultsComponent implements OnInit {
  results: ExamResult[] = [];
  isDownloading = false;

  constructor(private reportsService: ReportsService) {}

  ngOnInit(): void {
    this.reportsService.getExamResults().subscribe({
      next: (data) => this.results = data,
      error: (err) => console.error('Error fetching results', err)
    });
  }

  downloadPdf(): void {
    this.isDownloading = true;
    this.reportsService.getExamResultsPdf().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'ExamResults.pdf';
        a.click();
        window.URL.revokeObjectURL(url);
        this.isDownloading = false;
      },
      error: (err) => {
        console.error('Error downloading PDF', err);
        this.isDownloading = false;
      }
    });
  }
}
