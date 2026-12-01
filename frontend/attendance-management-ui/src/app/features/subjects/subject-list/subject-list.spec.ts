import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';

import { SubjectList } from './subject-list';
import { Subject } from '../subject.model';

describe('SubjectList', () => {
  let component: SubjectList;
  let fixture: ComponentFixture<SubjectList>;
  let httpMock: HttpTestingController;
  let router: Router;
  const apiUrl = 'https://localhost:7001/api/Subject';

  const mockSubjects: Subject[] = [
    {
      subjectId: 1,
      subjectName: 'Algorithms',
      subjectCode: 'CS101',
      departmentId: 1,
      departmentName: 'Computer Science'
    },
    {
      subjectId: 2,
      subjectName: 'Linear Algebra',
      subjectCode: 'MA101',
      departmentId: 2,
      departmentName: null
    }
  ];

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubjectList],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(SubjectList);
    component = fixture.componentInstance;
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
    vi.restoreAllMocks();
  });

  it('should create and load subjects via GET', () => {
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    expect(req.request.method).toBe('GET');
    req.flush(mockSubjects);

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component).toBeTruthy();
    expect(component.loading).toBe(false);
    expect(component.subjects).toEqual(mockSubjects);

    const rows = fixture.nativeElement.querySelectorAll('tbody tr');
    expect(rows.length).toBe(2);
    expect(rows[0].textContent).toContain('CS101');
    expect(rows[1].textContent).toContain('N/A');
  });

  it('should display empty message when no subjects are returned', () => {
    fixture.detectChanges();

    httpMock.expectOne(apiUrl).flush([]);
    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.subjects).toEqual([]);
    expect(fixture.nativeElement.textContent).toContain(
      'No subjects found. Add your first subject.'
    );
  });

  it('should handle HTTP error when loading subjects fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
    fixture.detectChanges();

    const req = httpMock.expectOne(apiUrl);
    req.flush('Server Error', { status: 500, statusText: 'Internal Server Error' });

    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(component.loading).toBe(false);
    expect(component.errorMessage).toBe('Unable to load subjects. Please try again.');
    expect(fixture.nativeElement.querySelector('.error-message')?.textContent).toContain(
      'Unable to load subjects. Please try again.'
    );
  });

  it('should navigate to edit page when editSubject is called', () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockSubjects);

    component.editSubject(1);
    expect(navigateSpy).toHaveBeenCalledWith(['/subjects/edit', 1]);
  });

  it('should delete subject, show alert, and reload list when confirmed', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {});

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockSubjects);

    component.deleteSubject(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);

    expect(alertSpy).toHaveBeenCalledWith('Subject deleted successfully!');

    const reloadReq = httpMock.expectOne(apiUrl);
    expect(reloadReq.request.method).toBe('GET');
    reloadReq.flush([mockSubjects[1]]);

    expect(component.subjects).toEqual([mockSubjects[1]]);
  });

  it('should not send DELETE request when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockSubjects);

    component.deleteSubject(1);

    httpMock.expectNone(`${apiUrl}/1`);
  });

  it('should alert error message when delete request fails', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    vi.spyOn(console, 'error').mockImplementation(() => {});
    const alertSpy = vi.spyOn(window, 'alert').mockImplementation(() => {});

    fixture.detectChanges();
    httpMock.expectOne(apiUrl).flush(mockSubjects);

    component.deleteSubject(1);

    const deleteReq = httpMock.expectOne(`${apiUrl}/1`);
    deleteReq.flush('Error', { status: 500, statusText: 'Server Error' });

    expect(alertSpy).toHaveBeenCalledWith('Unable to delete subject.');
  });
});
