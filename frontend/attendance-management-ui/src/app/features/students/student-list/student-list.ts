import { Component, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { Student } from '../student.model';
import { StudentService } from '../student.service';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css'
})
export class StudentList implements OnInit {

  students: Student[] = [];

  isLoading = false;
  errorMessage = '';

  constructor(
    private studentService: StudentService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  // Load all students
  loadStudents(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.studentService.getAll().subscribe({
      next: (data) => {
        this.students = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading students:', error);
        this.errorMessage = 'Unable to load students.';
        this.isLoading = false;
      }
    });
  }

  // Navigate to edit page
  editStudent(id: number): void {
    this.router.navigate(['/students/edit', id]);
  }

  // Delete student
  deleteStudent(id: number): void {
    const confirmDelete = confirm(
      'Are you sure you want to delete this student?'
    );

    if (!confirmDelete) return;

    this.studentService.delete(id).subscribe({
      next: () => {
        this.loadStudents();
      },
      error: (error) => {
        console.error('Error deleting student:', error);
        this.errorMessage = 'Unable to delete student.';
      }
    });
  }
}