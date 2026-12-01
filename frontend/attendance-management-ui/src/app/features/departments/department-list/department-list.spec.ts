import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';

import { DepartmentList } from './department-list';
import { Department } from '../department.model';

describe('DepartmentList', () => {
  let component: DepartmentList;
  let fixture: ComponentFixture<DepartmentList>;
  let httpMock: HttpTestingController;
  let router: Router;
  const apiUrl = 'https://localhost:7001/api/Department';

  const mockDepartments: Department[] = [
    { departmentId: 1, departmentName: 'Computer Science', description: 'CS Dept' },
    { departmentId: 2, departmentName: 'Mathematics', description: null }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DepartmentList],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(DepartmentList);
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

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockDepartments);

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component).toBeTruthy();
    expect(component.isLoading).toBe(false);
    expect(component.departments).toEqual(mockDepartments);

    const rows = fixture.nativeElement.querySelectorAll('tbody tr');
    expect(rows.length).toBe(2);
    expect(rows[0].textContent).toContain('Computer Science');
    expect(rows[1].textContent).toContain('-');
  });

  it('should display empty message when no departments are returned', () => {
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    req.flush([]);

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.departments).toEqual([]);
    expect(fixture.nativeElement.textContent).toContain('No departments found.');
  });

  it('should handle HTTP error when loading departments fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('Unable to load departments.');
    expect(fixture.nativeElement.querySelector('.error')?.textContent).toContain(
      'Unable to load departments.'
    );
  });

  it('should navigate to edit page when editDepartment is called', () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockDepartments);

    component.editDepartment(1);
    expect(navigateSpy).toHaveBeenCalledWith(['/departments/edit', 1]);
  });

  it('should delete department and reload list when confirmed', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockDepartments);

    component.deleteDepartment(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);

    const reloadReq = httpMock.expectOne(apiUrl);
    expect(reloadReq.request.method).toBe('GET');
    reloadReq.flush([mockDepartments[1]]);

    expect(component.departments).toEqual([mockDepartments[1]]);
  });

  it('should not send DELETE request when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockDepartments);

    component.deleteDepartment(1);

    httpMock.expectNone(`${apiUrl}/1`);
  });

  it('should set errorMessage when delete request fails', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    vi.spyOn(console, 'error').mockImplementation(() => {});

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockDepartments);

    component.deleteDepartment(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    deleteReq.flush('Error', { status: 500, statusText: 'Server Error' });

    expect(component.errorMessage).toBe('Unable to delete department.');
  });
});
