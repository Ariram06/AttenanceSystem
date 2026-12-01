import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';

import { DepartmentForm } from './department-form';
import { Department } from '../department.model';

describe('DepartmentForm', () => {
  const apiUrl = 'https://localhost:7001/api/Department';

  describe('Create Mode', () => {
    let component: DepartmentForm;
    let fixture: ComponentFixture<DepartmentForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [DepartmentForm],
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

      fixture = TestBed.createComponent(DepartmentForm);
      component = fixture.componentInstance;
      httpMock = TestBed.inject(HttpTestingController);
      router = TestBed.inject(Router);
      fixture.detectChanges();
    });

    afterEach(() => {
      httpMock.verify();
      vi.restoreAllMocks();
    });

    it('should create in create mode with empty invalid form', () => {
      expect(component).toBeTruthy();
      expect(component.isEditMode).toBe(false);
      expect(component.departmentForm.invalid).toBe(true);
    });

    it('should mark controls touched and skip HTTP call when form is invalid', () => {
      component.onSubmit();

      expect(component.departmentForm.get('departmentName')?.touched).toBe(true);
      httpMock.expectNone(apiUrl);
    });

    it('should create department via POST and navigate to /departments', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

      component.departmentForm.setValue({
        departmentName: 'Physics',
        description: 'Physics Department'
      });

      component.onSubmit();

      const req = httpMock.expectOne(apiUrl);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({
        departmentName: 'Physics',
        description: 'Physics Department'
      });

      const created: Department = {
        departmentId: 3,
        departmentName: 'Physics',
        description: 'Physics Department'
      };
      req.flush(created);

      expect(navigateSpy).toHaveBeenCalledWith(['/departments']);
    });

    it('should set errorMessage when create fails', () => {
      component.departmentForm.setValue({
        departmentName: 'Physics',
        description: ''
      });

      component.onSubmit();

      const req = httpMock.expectOne(apiUrl);
      req.flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to create department.');
    });

    it('should navigate to /departments when cancel is called', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

      component.cancel();

      expect(navigateSpy).toHaveBeenCalledWith(['/departments']);
    });
  });

  describe('Edit Mode', () => {
    let component: DepartmentForm;
    let fixture: ComponentFixture<DepartmentForm>;
    let httpMock: HttpTestingController;
    let router: Router;

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [DepartmentForm],
        providers: [
          provideRouter([]),
          provideHttpClient(),
          provideHttpClientTesting(),
          {
            provide: ActivatedRoute,
            useValue: { snapshot: { paramMap: convertToParamMap({ id: '1' }) } }
          }
        ]
      }).compileComponents();

      fixture = TestBed.createComponent(DepartmentForm);
      component = fixture.componentInstance;
      httpMock = TestBed.inject(HttpTestingController);
      router = TestBed.inject(Router);
    });

    afterEach(() => {
      httpMock.verify();
      vi.restoreAllMocks();
    });

    it('should load department via GET and populate form', () => {
      fixture.detectChanges();

      const req = httpMock.expectOne(`${apiUrl}/1`);
      expect(req.request.method).toBe('GET');
      req.flush({
        departmentId: 1,
        departmentName: 'Computer Science',
        description: 'CS Dept'
      });

      expect(component.isEditMode).toBe(true);
      expect(component.departmentId).toBe(1);
      expect(component.departmentForm.value).toEqual({
        departmentName: 'Computer Science',
        description: 'CS Dept'
      });
    });

    it('should set errorMessage when loading department fails', () => {
      fixture.detectChanges();

      const req = httpMock.expectOne(`${apiUrl}/1`);
      req.flush('Not Found', { status: 404, statusText: 'Not Found' });

      expect(component.errorMessage).toBe('Unable to load department.');
    });

    it('should update department via PUT and navigate to /departments', () => {
      const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
      fixture.detectChanges();

      httpMock.expectOne(`${apiUrl}/1`).flush({
        departmentId: 1,
        departmentName: 'Computer Science',
        description: 'CS Dept'
      });

      component.departmentForm.setValue({
        departmentName: 'Computer Engineering',
        description: 'Updated'
      });
      component.onSubmit();

      const putReq = httpMock.expectOne(`${apiUrl}/1`);
      expect(putReq.request.method).toBe('PUT');
      expect(putReq.request.body).toEqual({
        departmentName: 'Computer Engineering',
        description: 'Updated'
      });
      putReq.flush({
        departmentId: 1,
        departmentName: 'Computer Engineering',
        description: 'Updated'
      });

      expect(navigateSpy).toHaveBeenCalledWith(['/departments']);
    });

    it('should set errorMessage when update fails', () => {
      fixture.detectChanges();

      httpMock.expectOne(`${apiUrl}/1`).flush({
        departmentId: 1,
        departmentName: 'Computer Science',
        description: 'CS Dept'
      });

      component.onSubmit();

      const putReq = httpMock.expectOne(`${apiUrl}/1`);
      putReq.flush('Error', { status: 500, statusText: 'Server Error' });

      expect(component.errorMessage).toBe('Unable to update department.');
    });
  });
});
