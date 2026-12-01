import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'departments',
    loadComponent: () =>
      import('./features/departments/department-list/department-list')
        .then(m => m.DepartmentList)
  },
  {
    path: 'departments/create',
    loadComponent: () =>
      import('./features/departments/department-form/department-form')
        .then(m => m.DepartmentForm)
  },
  {
    path: 'departments/edit/:id',
    loadComponent: () =>
      import('./features/departments/department-form/department-form')
        .then(m => m.DepartmentForm)
  },

  {
  path: 'students',
  loadComponent: () =>
    import('./features/students/student-list/student-list')
      .then(m => m.StudentList)
},
{
  path: 'students/create',
  loadComponent: () =>
    import('./features/students/student-form/student-form')
      .then(m => m.StudentForm)
},
{
  path: 'students/edit/:id',
  loadComponent: () =>
    import('./features/students/student-form/student-form')
      .then(m => m.StudentForm)
},

{
  path: 'subjects',
  loadComponent: () =>
    import('./features/subjects/subject-list/subject-list')
      .then(m => m.SubjectList)
},
{
  path: 'subjects/create',
  loadComponent: () =>
    import('./features/subjects/subject-form/subject-form')
      .then(m => m.SubjectForm)
},
{
  path: 'subjects/edit/:id',
  loadComponent: () =>
    import('./features/subjects/subject-form/subject-form')
      .then(m => m.SubjectForm)
},
  {
    path: '',
    redirectTo: 'departments',
    pathMatch: 'full'
  },

  
];