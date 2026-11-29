import { Component, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { Department } from '../department.model';
import { DepartmentService } from '../department.service';

@Component({
  selector: 'app-department-list',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './department-list.html',
  styleUrl: './department-list.css'
})
export class DepartmentList implements OnInit {

  departments: Department[] = [];

  errorMessage = '';
  isLoading = false;

  constructor(
    private departmentService: DepartmentService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.departmentService.getAll().subscribe({
      next: (data) => {
        this.departments = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to load departments.';
        this.isLoading = false;
      }
    });
  }

  editDepartment(id: number): void {
    this.router.navigate(['/departments/edit', id]);
  }

  deleteDepartment(id: number): void {
    const confirmed = confirm('Are you sure you want to delete this department?');

    if (!confirmed) {
      return;
    }

    this.departmentService.delete(id).subscribe({
      next: () => {
        this.loadDepartments();
      },
      error: (error) => {
        console.error(error);
        this.errorMessage = 'Unable to delete department.';
      }
    });
  }
}