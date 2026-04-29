import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { ClassService } from '../../../core/services/class.service';
import { Class } from '../../../core/models/class.model';

@Component({
  selector: 'app-class-list',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule],
  templateUrl: './class-list.component.html'
})
export class ClassListComponent implements OnInit {
  classes: Class[] = [];

  constructor(private classService: ClassService) {}

  ngOnInit(): void {
    this.loadClasses();
  }

  loadClasses(): void {
    this.classService.getClasses().subscribe({
      next: (data) => this.classes = data,
      error: (err) => console.error('Error loading classes', err)
    });
  }

  deleteClass(id: number): void {
    if (confirm('Are you sure you want to delete this class?')) {
      this.classService.deleteClass(id).subscribe({
        next: () => this.loadClasses(),
        error: (err) => console.error('Error deleting class', err)
      });
    }
  }
}
