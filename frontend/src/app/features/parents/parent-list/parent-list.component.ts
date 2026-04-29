import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { ParentService } from '../../../core/services/parent.service';
import { Parent } from '../../../core/models/parent.model';

@Component({
  selector: 'app-parent-list',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule],
  templateUrl: './parent-list.component.html',
  styleUrl: './parent-list.component.css'
})
export class ParentListComponent implements OnInit {
  parents: Parent[] = [];

  constructor(private parentService: ParentService) {}

  ngOnInit(): void {
    this.loadParents();
  }

  loadParents(): void {
    this.parentService.getParents().subscribe({
      next: (data) => this.parents = data,
      error: (err) => console.error('Error loading parents', err)
    });
  }

  addParent(): void {
    console.log('Add parent clicked');
  }

  deleteParent(id: number): void {
    if (confirm('Are you sure you want to delete this parent?')) {
      this.parentService.deleteParent(id).subscribe({
        next: () => this.loadParents(),
        error: (err) => console.error('Error deleting parent', err)
      });
    }
  }
}
