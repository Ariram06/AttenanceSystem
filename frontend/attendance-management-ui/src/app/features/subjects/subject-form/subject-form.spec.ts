import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';

import { SubjectForm } from './subject-form';
import { Department } from '../../departments/department.model';
import { Subject } from '../subject.model';

describe('SubjectForm', () => {
  const subjectApiUrl = 'https://localhost:7001/api/Subject';
  const departmentApiUrl = 'https://localhost:7001/api/Department';

  const mockDepartments: Department[] = [
    { departmentId: 1, departmentName: 'Computer Science', description: null },
    { departmentId: 2, departmentName: 'Mathematics', description: null }
  ];

  describe('Create Mode', () => {
    let component: SubjectForm;
    let fixture: ComponentFixture<SubjectForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [SubjectForm],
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

      fixture = TestBed.createComponent(SubjectForm);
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

    it('should validate required and maxLength fields before submitting', () => {
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.subjectForm.setValue({
        subjectName: 'Algorithms',
        subjectCode: 'A'.repeat(21),
        departmentId: '1'
      });

      component.onSubmit();

      expect(component.subjectForm.get('subjectCode')?.hasError('maxlength')).toBe(true);
      expect(component.subjectForm.invalid).toBe(true);
      httpMock.expectNone(subjectApiUrl);
    });

    it('should create subject via POST, alert, and navigate to /subjects', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
      const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {});
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.subjectForm.setValue({
        subjectName: 'Operating Systems',
        subjectCode: 'CS301',
        departmentId: '1'
      });

      component.onSubmit();

      expect(component.loading).toBe(true);

      const postReq = httpMock.expectOne(subjectApiUrl);
      expect(postReq.request.method).toBe('POST');
      expect(postReq.request.body).toEqual({
        subjectName: 'Operating Systems',
        subjectCode: 'CS301',
        departmentId: 1
      });

      postReq.flush({
        subjectId: 4,
        subjectName: 'Operating Systems',
        subjectCode: 'CS301',
        departmentId: 1,
        departmentName: 'Computer Science'
      });

      expect(alertSpy).toHaveBeenCalledWith('Subject created successfully!');
      expect(navigateSpy).toHaveBeenCalledWith(['/subjects']);
    });

    it('should set errorMessage and reset loading when create fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();
      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);

      component.subjectForm.setValue({
        subjectName: 'Operating Systems',
        subjectCode: 'CS301',
        departmentId: '1'
      });

      component.onSubmit();

      httpMock
        .expectOne(subjectApiUrl)
        .flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to create subject.');
      expect(component.loading).toBe(false);
    });
  });

  describe('Edit Mode', () => {
    let component: SubjectForm;
    let fixture: ComponentFixture<SubjectForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    const existingSubject: Subject = {
      subjectId: 3,
      subjectName: 'Algorithms',
      subjectCode: 'CS101',
      departmentId: 1,
      departmentName: 'Computer Science'
    };

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [SubjectForm],
        providers: [
          provideRouter([]),
          provideHttpClient(),
          provideHttpClientTesting(),
          {
            provide: ActivatedRoute,
            useValue: { snapshot: { paramMap: convertToParamMap({ id: '3' }) } }
          }
        ]
      }).compileComponents();

      fixture = TestBed.createComponent(SubjectForm);
      component = fixture.componentInstance;
      httpMock = TestBed.inject(HttpTestingController);
      router = TestBed.inject(Router);
    });

    afterEach(() => {
      httpMock.verify();
      vi.restoreAllMocks();
    });

    it('should load departments and subject details via GET and patch form', () => {
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      const subjectReq = httpMock.expectOne(`${subjectApiUrl}/3`);
      expect(subjectReq.request.method).toBe('GET');
      subjectReq.flush(existingSubject);

      expect(component.isEditMode).toBe(true);
      expect(component.subjectId).toBe(3);
      expect(component.loading).toBe(false);
      expect(component.subjectForm.value).toEqual({
        subjectName: 'Algorithms',
        subjectCode: 'CS101',
        departmentId: '1'
      });
    });

    it('should set errorMessage and reset loading when loading subject fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock
        .expectOne(`${subjectApiUrl}/3`)
        .flush('Not Found', { status: 404, statusText: 'Not Found' });

      expect(component.errorMessage).toBe('Unable to load subject details.');
      expect(component.loading).toBe(false);
    });

    it('should update subject via PUT, alert, and navigate to /subjects', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
      const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock.expectOne(`${subjectApiUrl}/3`).flush(existingSubject);

      component.subjectForm.patchValue({
        subjectName: 'Advanced Algorithms',
        departmentId: '2'
      });
      component.onSubmit();

      const putReq = httpMock.expectOne(`${subjectApiUrl}/3`);
      expect(putReq.request.method).toBe('PUT');
      expect(putReq.request.body).toEqual({
        subjectName: 'Advanced Algorithms',
        subjectCode: 'CS101',
        departmentId: 2
      });
      putReq.flush({ ...existingSubject, subjectName: 'Advanced Algorithms', departmentId: 2 });

      expect(alertSpy).toHaveBeenCalledWith('Subject updated successfully!');
      expect(navigateSpy).toHaveBeenCalledWith(['/subjects']);
    });

    it('should set errorMessage and reset loading when update fails', () => {
      vi.spyOn(console, 'error').mockImplementation(() => {});
      fixture.detectChanges();

      httpMock.expectOne(departmentApiUrl).flush(mockDepartments);
      httpMock.expectOne(`${subjectApiUrl}/3`).flush(existingSubject);

      component.onSubmit();

      httpMock
        .expectOne(`${subjectApiUrl}/3`)
        .flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to update subject.');
      expect(component.loading).toBe(false);
    });
  });
});
