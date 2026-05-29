import { Routes } from '@angular/router';

export const REPORTING_ROUTES: Routes = [
  { path: '', redirectTo: 'operational', pathMatch: 'full' },
  { path: 'mra',         loadComponent: () => import('./mra-reports/mra-reports.component').then(m => m.MraReportsComponent) },
  { path: 'operational', loadComponent: () => import('./operational/operational-reports.component').then(m => m.OperationalReportsComponent) },
];
