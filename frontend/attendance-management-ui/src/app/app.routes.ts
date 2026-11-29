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
    path: '',
    redirectTo: 'departments',
    pathMatch: 'full'
  }
];