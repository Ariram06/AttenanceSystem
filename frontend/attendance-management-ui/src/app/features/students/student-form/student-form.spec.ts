import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';

import { StudentForm } from './student-form';
import { Department } from '../../departments/department.model';
import { Student } from '../student.model';

describe('StudentForm', () => {
  const studentApiUrl = 'https://localhost:7001/api/Student';
  const departmentApiUrl = 'https://localhost:7001/api/Department';

  const mockDepartments: Department[] = [
    { departmentId: 1, departmentName: 'Computer Science', description: null },
    { departmentId: 2, departmentName: 'Mathematics', description: null }
  ];

  describe('Create Mode', () => {
    let component: StudentForm;
    let fixture: ComponentFixture<StudentForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [StudentForm],
        providers: [
          provideRouter([]),
          provideHttpClient(),
          provideHttpClientTesting(),
          {
            provide: ActivatedRoute,
            useValue: { snapshot: { paramMap: convertToParamMap({}) } }
          }
        ]
      }).compileComponents();

      fixture = TestBed.createComponent(StudentForm);
      component = fixture.componentInstance;
      httpMock = TestBed.inject(HttpTestingController);
      router = TestBed.inject(Router);
    });

    afterEach(() => {
      httpMock.verify();
      vi.restoreAllMocks();
    });

    it('should create and load departments via GET', () => {
      fixture.detectChanges();

      const deptReq = httpMock.expectOne(departmentApiUrl);
      expect(deptReq.request.method).toBe('GET');
      deptReq.flush(mockDepartments);

      expect(component).toBeTruthy();
      expect(component.isEditMode).toBe(false);
      expect(component.departments).toEqual(mockDepartments);
    });

    it('should set errorMessage when loading departments fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock
        .expectOne(departmentApiUrl)
        .flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to load departments.');
    });

    it('should validate required fields and email format before submitting', () => {
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.studentForm.patchValue({
        studentName: 'Alice',
        email: 'not-an-email',
        departmentId: '1'
      });

      component.onSubmit();

      expect(component.studentForm.get('email')?.hasError('email')).toBe(true);
      expect(component.studentForm.invalid).toBe(true);
      httpMock.expectNone(studentApiUrl);
    });

    it('should create student via POST with numeric departmentId and null phone when blank', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.studentForm.setValue({
        studentName: 'Alice',
        email: 'alice@example.com',
        phone: '',
        departmentId: '2'
      });

      component.onSubmit();

      expect(component.isSubmitting).toBe(true);

      const postReq = httpMock.expectOne(studentApiUrl);
      expect(postReq.request.method).toBe('POST');
      expect(postReq.request.body).toEqual({
        studentName: 'Alice',
        email: 'alice@example.com',
        phone: null,
        departmentId: 2
      });

      const created: Student = {
        studentId: 10,
        studentName: 'Alice',
        email: 'alice@example.com',
        phone: null,
        departmentId: 2,
        departmentName: 'Mathematics'
      };
      postReq.flush(created);

      expect(navigateSpy).toHaveBeenCalledWith(['/students']);
    });

    it('should set errorMessage and reset isSubmitting when create fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.studentForm.setValue({
        studentName: 'Alice',
        email: 'alice@example.com',
        phone: '1234567890',
        departmentId: '1'
      });

      component.onSubmit();

      httpMock
        .expectOne(studentApiUrl)
        .flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to create student.');
      expect(component.isSubmitting).toBe(false);
    });
  });

  describe('Edit Mode', () => {
    let component: StudentForm;
    let fixture: ComponentFixture<StudentForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    const existingStudent: Student = {
      studentId: 5,
      studentName: 'Bob',
      email: 'bob@example.com',
      phone: '5551234',
      departmentId: 1,
      departmentName: 'Computer Science'
    };

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [StudentForm],
        providers: [
          provideRouter([]),
          provideHttpClient(),
          provideHttpClientTesting(),
          {
            provide: ActivatedRoute,
            useValue: { snapshot: { paramMap: convertToParamMap({ id: '5' }) } }
          }
        ]
      }).compileComponents();

      fixture = TestBed.createComponent(StudentForm);
      component = fixture.componentInstance;
      httpMock = TestBed.inject(HttpTestingController);
      router = TestBed.inject(Router);
    });

    afterEach(() => {
      httpMock.verify();
      vi.restoreAllMocks();
    });

    it('should load departments and student details via GET and patch form', () => {
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      const studentReq = httpMock.expectOne(`${studentApiUrl}/5`);
      expect(studentReq.request.method).toBe('GET');
      studentReq.flush(existingStudent);

      expect(component.isEditMode).toBe(true);
      expect(component.studentId).toBe(5);
      expect(component.studentForm.value).toEqual({
        studentName: 'Bob',
        email: 'bob@example.com',
        phone: '5551234',
        departmentId: 1
      });
    });

    it('should set errorMessage when loading student fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock
        .expectOne(`${studentApiUrl}/5`)
        .flush('Not Found', { status: 404, statusText: 'Not Found' });

      expect(component.errorMessage).toBe('Unable to load student details.');
    });

    it('should update student via PUT and navigate to /students', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock.expectOne(`${studentApiUrl}/5`).flush(existingStudent);

      component.studentForm.patchValue({
        studentName: 'Bob Updated',
        departmentId: '2'
      });
      component.onSubmit();

      const putReq = httpMock.expectOne(`${studentApiUrl}/5`);
      expect(putReq.request.method).toBe('PUT');
      expect(putReq.request.body).toEqual({
        studentName: 'Bob Updated',
        email: 'bob@example.com',
        phone: '5551234',
        departmentId: 2
      });
      putReq.flush({ ...existingStudent, studentName: 'Bob Updated', departmentId: 2 });

      expect(navigateSpy).toHaveBeenCalledWith(['/students']);
    });

    it('should set errorMessage and reset isSubmitting when update fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock.expectOne(`${studentApiUrl}/5`).flush(existingStudent);

      component.onSubmit();

      httpMock
        .expectOne(`${studentApiUrl}/5`)
        .flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to update student.');
      expect(component.isSubmitting).toBe(false);
    });
  });
});
