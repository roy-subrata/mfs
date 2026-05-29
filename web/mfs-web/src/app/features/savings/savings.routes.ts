import { Routes } from '@angular/router';

export const SAVINGS_ROUTES: Routes = [
  { path: '', loadComponent: () => import('./savings-list/savings-list.component').then(m => m.SavingsListComponent) },
  { path: 'new', loadComponent: () => import('./savings-form/savings-form.component').then(m => m.SavingsFormComponent) },
];
