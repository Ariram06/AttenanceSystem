import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { SubjectService } from './subject.service';
import { CreateSubject, Subject, UpdateSubject } from './subject.model';

describe('SubjectService', () => {
  let service: SubjectService;
  let httpTestingController: HttpTestingController;
  const apiUrl = 'https://localhost:7001/api/Subject';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(SubjectService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all subjects via GET', () => {
    const mockSubjects: Subject[] = [
      {
        subjectId: 1,
        subjectName: 'Algorithms',
        subjectCode: 'CS101',
        departmentId: 1,
        departmentName: 'Computer Science'
      }
    ];

    service.getAll().subscribe((subjects) => {
      expect(subjects).toEqual(mockSubjects);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockSubjects);
  });

  it('should fetch a single subject by ID via GET', () => {
    const mockSubject: Subject = {
      subjectId: 1,
      subjectName: 'Algorithms',
      subjectCode: 'CS101',
      departmentId: 1,
      departmentName: 'Computer Science'
    };

    service.getById(1).subscribe((subject) => {
      expect(subject).toEqual(mockSubject);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockSubject);
  });

  it('should create a subject via POST', () => {
    const payload: CreateSubject = {
      subjectName: 'Database Systems',
      subjectCode: 'CS202',
      departmentId: 1
    };
    const mockResponse: Subject = {
      subjectId: 2,
      ...payload,
      departmentName: 'Computer Science'
    };

    service.create(payload).subscribe((subject) => {
      expect(subject).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(apiUrl);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should update a subject via PUT', () => {
    const payload: UpdateSubject = {
      subjectName: 'Data Structures & Algorithms',
      subjectCode: 'CS102',
      departmentId: 1
    };
    const mockResponse: Subject = {
      subjectId: 1,
      ...payload,
      departmentName: 'Computer Science'
    };

    service.update(1, payload).subscribe((subject) => {
      expect(subject).toEqual(mockResponse);
    });

    const req = httpTestingController.expectOne(`${apiUrl}/1`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(payload);
    req.flush(mockResponse);
  });

  it('should delete a subject via DELETE', () => {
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

  it('should propagate HTTP error on failed create request', () => {
    let errorStatus = 0;

    service
      .create({ subjectName: 'Bad', subjectCode: 'BAD', departmentId: 0 })
      .subscribe({
        next: () => {
          throw new Error('Expected HTTP error');
        },
        error: (err) => {
          errorStatus = err.status;
        }
      });

    const req = httpTestingController.expectOne(apiUrl);
    req.flush('Bad Request', { status: 400, statusText: 'Bad Request' });
    expect(errorStatus).toBe(400);
  });
});
