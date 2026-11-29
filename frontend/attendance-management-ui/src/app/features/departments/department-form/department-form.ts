import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { DepartmentService } from '../department.service';

@Component({
  selector: 'app-department-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './department-form.html',
  styleUrl: './department-form.css'
})
export class DepartmentForm implements OnInit {

  departmentForm: FormGroup;
  departmentId: number | null = null;

  isEditMode = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private departmentService: DepartmentService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.departmentForm = this.fb.group({
      departmentName: ['', Validators.required],
      description: ['']
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.departmentId = Number(id);
      this.isEditMode = true;
      this.loadDepartment();
    }
  }

  loadDepartment(): void {
    if (this.departmentId === null) {
      return;
    }

    this.departmentService.getById(this.departmentId).subscribe({
      next: (department) => {
        this.departmentForm.patchValue({
          departmentName: department.departmentName,
          description: department.description
        });
      },
      error: () => {
        this.errorMessage = 'Unable to load department.';
      }
    });
  }

  onSubmit(): void {
    if (this.departmentForm.invalid) {
      this.departmentForm.markAllAsTouched();
      return;
    }

    const department = this.departmentForm.value;

    if (this.isEditMode && this.departmentId !== null) {
      this.departmentService.update(this.departmentId, department).subscribe({
        next: () => {
          this.router.navigate(['/departments']);
        },
        error: () => {
          this.errorMessage = 'Unable to update department.';
        }
      });
    } else {
      this.departmentService.create(department).subscribe({
        next: () => {
          this.router.navigate(['/departments']);
        },
        error: () => {
          this.errorMessage = 'Unable to create department.';
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/departments']);
  }
}