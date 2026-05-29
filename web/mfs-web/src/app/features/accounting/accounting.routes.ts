import { Routes } from '@angular/router';

export const ACCOUNTING_ROUTES: Routes = [
  { path: '', redirectTo: 'journal-entries', pathMatch: 'full' },
  { path: 'chart-of-accounts', loadComponent: () => import('./chart-of-accounts/chart-of-accounts.component').then(m => m.ChartOfAccountsComponent) },
  { path: 'journal-entries',   loadComponent: () => import('./journal-entries/journal-entries.component').then(m => m.JournalEntriesComponent) },
];
