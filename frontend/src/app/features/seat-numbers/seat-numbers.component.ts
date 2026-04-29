import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { ReportsService, SeatNumber } from '../../core/services/reports.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-seat-numbers',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './seat-numbers.component.html',
  styleUrl: './seat-numbers.component.css'
})
export class SeatNumbersComponent implements OnInit {
  seatNumbers: SeatNumber[] = [];
  isDownloading = false;

  constructor(private reportsService: ReportsService) {}

  ngOnInit(): void {
    this.reportsService.getSeatNumbers().subscribe({
      next: (data) => this.seatNumbers = data,
      error: (err) => console.error('Error fetching seat numbers', err)
    });
  }

  downloadPdf(): void {
    this.isDownloading = true;
    this.reportsService.getSeatNumbersPdf().subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'SeatNumbers.pdf';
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
  getSlipsPdfUrl(): string {
    return `${environment.apiUrl}/reports/seat-slips/pdf`;
  }
}
