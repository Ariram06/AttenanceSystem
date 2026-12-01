
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  Subject,
  CreateSubject,
  UpdateSubject
} from './subject.model';

@Injectable({
  providedIn: 'root'
})
export class SubjectService {

  private http = inject(HttpClient);

  // Change the port if your backend uses a different HTTPS port.
  private apiUrl = 'https://localhost:7001/api/Subject';

  // Get all subjects
  getAll(): Observable<Subject[]> {
    return this.http.get<Subject[]>(this.apiUrl);
  }

  // Get subject by ID
  getById(id: number): Observable<Subject> {
    return this.http.get<Subject>(`${this.apiUrl}/${id}`);
  }

  // Create subject
  create(subject: CreateSubject): Observable<Subject> {
    return this.http.post<Subject>(this.apiUrl, subject);
  }

  // Update subject
  update(id: number, subject: UpdateSubject): Observable<Subject> {
    return this.http.put<Subject>(`${this.apiUrl}/${id}`, subject);
  }

  // Delete subject
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
