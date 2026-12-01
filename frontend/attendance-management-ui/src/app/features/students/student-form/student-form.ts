import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

import { StudentService } from '../student.service';
import { DepartmentService } from '../../departments/department.service';
import { Department } from '../../departments/department.model';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './student-form.html',
  styleUrl: './student-form.css'
})
export class StudentForm implements OnInit {

  studentForm: FormGroup;
  departments: Department[] = [];

  studentId: number | null = null;
  isEditMode = false;
  isSubmitting = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private studentService: StudentService,
    private departmentService: DepartmentService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.studentForm = this.fb.group({
      studentName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: [''],
      departmentId: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadDepartments();

    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.studentId = Number(id);
      this.isEditMode = true;
      this.loadStudent(this.studentId);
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

  // Load existing student for editing
  loadStudent(id: number): void {
    this.studentService.getById(id).subscribe({
      next: (student) => {
        this.studentForm.patchValue({
          studentName: student.studentName,
          email: student.email,
          phone: student.phone,
          departmentId: student.departmentId
        });
      },
      error: (error) => {
        console.error('Error loading student:', error);
        this.errorMessage = 'Unable to load student details.';
      }
    });
  }

  // Create or update student
  onSubmit(): void {
    if (this.studentForm.invalid) {
      this.studentForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const formData = {
      ...this.studentForm.value,
      departmentId: Number(this.studentForm.value.departmentId),
      phone: this.studentForm.value.phone || null
    };

    if (this.isEditMode && this.studentId !== null) {

      this.studentService.update(this.studentId, formData).subscribe({
        next: () => {
          this.router.navigate(['/students']);
        },
        error: (error) => {
          console.error('Error updating student:', error);
          this.errorMessage = 'Unable to update student.';
          this.isSubmitting = false;
        }
      });

    } else {

      this.studentService.create(formData).subscribe({
        next: () => {
          this.router.navigate(['/students']);
        },
        error: (error) => {
          console.error('Error creating student:', error);
          this.errorMessage = 'Unable to create student.';
          this.isSubmitting = false;
        }
      });

    }
  }
}