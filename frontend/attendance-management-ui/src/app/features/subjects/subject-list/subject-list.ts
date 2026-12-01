
import { Component, OnInit, inject } from '@angular/core';
import { RouterLink, Router } from '@angular/router';

import { Subject } from '../subject.model';
import { SubjectService } from '../subject.service';

@Component({
  selector: 'app-subject-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './subject-list.html',
  styleUrl: './subject-list.css'
})
export class SubjectList implements OnInit {

  private subjectService = inject(SubjectService);
  private router = inject(Router);

  subjects: Subject[] = [];
  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadSubjects();
  }

  // Load all subjects
  loadSubjects(): void {
    this.loading = true;
    this.errorMessage = '';

    this.subjectService.getAll().subscribe({
      next: (data) => {
        this.subjects = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading subjects:', error);
        this.errorMessage = 'Unable to load subjects. Please try again.';
        this.loading = false;
      }
    });
  }

  // Navigate to edit form
  editSubject(id: number): void {
    this.router.navigate(['/subjects/edit', id]);
  }

  // Delete subject
  deleteSubject(id: number): void {
    const confirmed = confirm(
      'Are you sure you want to delete this subject?'
    );

    if (!confirmed) {
      return;
    }

    this.subjectService.delete(id).subscribe({
      next: () => {
        alert('Subject deleted successfully!');
        this.loadSubjects();
      },
      error: (error) => {
        console.error('Error deleting subject:', error);
        alert('Unable to delete subject.');
      }
    });
  }
}
