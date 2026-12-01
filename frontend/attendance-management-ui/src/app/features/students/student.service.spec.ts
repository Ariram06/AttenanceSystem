import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { StudentService } from './student.service';
import { CreateStudent, Student, UpdateStudent } from './student.model';

describe('StudentService', () => {
  let service: StudentService;
  let httpTestingController: HttpTestingController;
  const apiUrl = 'https://localhost:7001/api/Student';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(StudentService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all students via GET', () => {
    const mockStudents: Student[] = [
      {
        studentId: 1,
        studentName: 'Alice',
        email: 'alice@example.com',
        phone: '1234567890',
        departmentId: 1,
        departmentName: 'Computer Science'
      }
    ];

    service.getAll().subscribe((students) => {
      expect(students).toEqual(mockStudents);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockStudents);
  });

  it('should fetch a single student by ID via GET', () => {
    const mockStudent: Student = {
      studentId: 1,
      studentName: 'Alice',
      email: 'alice@example.com',
      phone: null,
      departmentId: 1,
      departmentName: 'Computer Science'
    };

    service.getById(1).subscribe((student) => {
      expect(student).toEqual(mockStudent);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockStudent);
  });

  it('should create a student via POST', () => {
    const payload: CreateStudent = {
      studentName: 'Bob',
      email: 'bob@example.com',
      phone: '9876543210',
      departmentId: 2
    };
    const mockResponse: Student = {
      studentId: 2,
      ...payload,
      departmentName: 'Mathematics'
    };

    service.create(payload).subscribe((student) => {
      expect(student).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should update a student via PUT', () => {
    const payload: UpdateStudent = {
      studentName: 'Alice Updated',
      email: 'alice.updated@example.com',
      phone: null,
      departmentId: 1
    };
    const mockResponse: Student = {
      studentId: 1,
      ...payload,
      departmentName: 'Computer Science'
    };

    service.update(1, payload).subscribe((student) => {
      expect(student).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should delete a student via DELETE', () => {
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

  it('should propagate HTTP error on failed getById request', () => {
    let errorStatus = 0;

    service.getById(999).subscribe({
      next: () => {
        throw new Error('Expected HTTP error');
      },
      error: (err) => {
        errorStatus = err.status;
      }
    });

    const req = httpTestingController.expectOne(`${apiUrl}/999`);
    req.flush('Not Found', { status: 404, statusText: 'Not Found' });
    expect(errorStatus).toBe(404);
  });
});
