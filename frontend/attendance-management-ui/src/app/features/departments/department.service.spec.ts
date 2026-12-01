import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { DepartmentService } from './department.service';
import {
  CreateDepartment,
  Department,
  UpdateDepartment
} from './department.model';

describe('DepartmentService', () => {
  let service: DepartmentService;
  let httpTestingController: HttpTestingController;
  const apiUrl = 'https://localhost:7001/api/Department';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(DepartmentService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all departments via GET', () => {
    const mockDepartments: Department[] = [
      { departmentId: 1, departmentName: 'Computer Science', description: 'CS Dept' },
      { departmentId: 2, departmentName: 'Mathematics', description: null }
    ];

    service.getAll().subscribe((departments) => {
      expect(departments).toEqual(mockDepartments);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockDepartments);
  });

  it('should fetch a single department by ID via GET', () => {
    const mockDepartment: Department = {
      departmentId: 1,
      departmentName: 'Computer Science',
      description: 'CS Dept'
    };

    service.getById(1).subscribe((department) => {
      expect(department).toEqual(mockDepartment);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockDepartment);
  });

  it('should create a department via POST', () => {
    const payload: CreateDepartment = {
      departmentName: 'Physics',
      description: 'Physics Dept'
    };
    const mockResponse: Department = { departmentId: 3, ...payload };

    service.create(payload).subscribe((department) => {
      expect(department).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should update a department via PUT', () => {
    const payload: UpdateDepartment = {
      departmentName: 'Computer Engineering',
      description: 'Updated description'
    };
    const mockResponse: Department = { departmentId: 1, ...payload };

    service.update(1, payload).subscribe((department) => {
      expect(department).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should delete a department via DELETE', () => {
    let completed = false;

    service.delete(1).subscribe({
      next: () => {
        completed = true;
      }
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
    expect(completed).toBe(true);
  });

  it('should propagate HTTP error on failed getAll request', () => {
    let errorStatus = 0;

    service.getAll().subscribe({
      next: () => {
        throw new Error('Expected HTTP error');
      },
      error: (err) => {
        errorStatus = err.status;
      }
    });

    const req = httpTestingController.expectOne(apiUrl);
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });
    expect(errorStatus).toBe(500);
  });
});
