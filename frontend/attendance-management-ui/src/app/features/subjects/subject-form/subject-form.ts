
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

import { SubjectService } from '../subject.service';
import { DepartmentService } from '../../departments/department.service';
import { Department } from '../../departments/department.model';

@Component({
  selector: 'app-subject-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './subject-form.html',
  styleUrl: './subject-form.css'
})
export class SubjectForm implements OnInit {

  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  private subjectService = inject(SubjectService);
  private departmentService = inject(DepartmentService);

  departments: Department[] = [];

  isEditMode = false;
  subjectId: number | null = null;

  loading = false;
  errorMessage = '';

  subjectForm = this.fb.group({
    subjectName: ['', [Validators.required, Validators.maxLength(100)]],
    subjectCode: ['', [Validators.required, Validators.maxLength(20)]],
    departmentId: ['', Validators.required]
  });

  ngOnInit(): void {
    this.loadDepartments();

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.isEditMode = true;
      this.subjectId = Number(id);
      this.loadSubject(this.subjectId);
    }
  }

  // Load departments for dropdown
  loadDepartments(): void {
    this.departmentService.getAll().subscribe({
      next: (data) => {
        this.departments = data;
      },
      error: (error) => {
        console.error('Error loading departments:', error);
        this.errorMessage = 'Unable to load departments.';
      }
    });
  }

  // Load existing subject for editing
  loadSubject(id: number): void {
    this.loading = true;

    this.subjectService.getById(id).subscribe({
      next: (subject) => {
        this.subjectForm.patchValue({
          subjectName: subject.subjectName,
          subjectCode: subject.subjectCode,
          departmentId: subject.departmentId.toString()
        });

        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading subject:', error);
        this.errorMessage = 'Unable to load subject details.';
        this.loading = false;
      }
    });
  }

  // Create or update subject
  onSubmit(): void {
    if (this.subjectForm.invalid) {
      this.subjectForm.markAllAsTouched();
      return;
    }

    const formValue = this.subjectForm.getRawValue();

    const subjectData = {
      subjectName: formValue.subjectName!,
      subjectCode: formValue.subjectCode!,
      departmentId: Number(formValue.departmentId)
    };

    this.loading = true;
    this.errorMessage = '';

    if (this.isEditMode && this.subjectId !== null) {

      this.subjectService.update(this.subjectId, subjectData).subscribe({
        next: () => {
          alert('Subject updated successfully!');
          this.router.navigate(['/subjects']);
        },
        error: (error) => {
          console.error('Error updating subject:', error);
          this.errorMessage = 'Unable to update subject.';
          this.loading = false;
        }
      });

    } else {

      this.subjectService.create(subjectData).subscribe({
        next: () => {
          alert('Subject created successfully!');
          this.router.navigate(['/subjects']);
        },
        error: (error) => {
          console.error('Error creating subject:', error);
          this.errorMessage = 'Unable to create subject.';
          this.loading = false;
        }
      });

    }
  }
}
