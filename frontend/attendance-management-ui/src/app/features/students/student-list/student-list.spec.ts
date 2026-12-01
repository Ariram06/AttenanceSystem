import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';

import { StudentList } from './student-list';
import { Student } from '../student.model';

describe('StudentList', () => {
  let component: StudentList;
  let fixture: ComponentFixture<StudentList>;
  let httpMock: HttpTestingController;
  let router: Router;
  const apiUrl = 'https://localhost:7001/api/Student';

  const mockStudents: Student[] = [
    {
      studentId: 1,
      studentName: 'Alice',
      email: 'alice@example.com',
      phone: '1234567890',
      departmentId: 1,
      departmentName: 'Computer Science'
    },
    {
      studentId: 2,
      studentName: 'Bob',
      email: 'bob@example.com',
      phone: null,
      departmentId: 2,
      departmentName: null
    }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StudentList],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(StudentList);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
    vi.restoreAllMocks();
  });

  it('should create and load students via GET', () => {
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockStudents);

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component).toBeTruthy();
    expect(component.isLoading).toBe(false);
    expect(component.students).toEqual(mockStudents);

    const rows = fixture.nativeElement.querySelectorAll('tbody tr');
    expect(rows.length).toBe(2);
    expect(rows[0].textContent).toContain('Alice');
    expect(rows[1].textContent).toContain('bob@example.com');
  });

  it('should display empty message when no students are returned', () => {
    fixture.detectChanges();

    httpMock.expectOne(apiUrl).flush([]);
    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.students).toEqual([]);
    expect(fixture.nativeElement.textContent).toContain(
      'No students found. Add your first student!'
    );
  });

  it('should handle HTTP error when loading students fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.isLoading).toBe(false);
    expect(component.errorMessage).toBe('Unable to load students.');
    expect(fixture.nativeElement.querySelector('.error')?.textContent).toContain(
      'Unable to load students.'
    );
  });

  it('should navigate to edit page when editStudent is called', () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockStudents);

    component.editStudent(1);
    expect(navigateSpy).toHaveBeenCalledWith(['/students/edit', 1]);
  });

  it('should delete student and reload list when confirmed', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockStudents);

    component.deleteStudent(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);

    const reloadReq = httpMock.expectOne(apiUrl);
    expect(reloadReq.request.method).toBe('GET');
    reloadReq.flush([mockStudents[1]]);

    expect(component.students).toEqual([mockStudents[1]]);
  });

  it('should not send DELETE request when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockStudents);

    component.deleteStudent(1);

    httpMock.expectNone(`${apiUrl}/1`);
  });

  it('should set errorMessage when delete request fails', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    vi.spyOn(console, 'error').mockImplementation(() => {});

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockStudents);

    component.deleteStudent(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    deleteReq.flush('Error', { status: 500, statusText: 'Server Error' });

    expect(component.errorMessage).toBe('Unable to delete student.');
  });
});
