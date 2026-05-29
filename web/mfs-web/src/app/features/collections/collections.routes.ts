import { Routes } from '@angular/router';

export const COLLECTIONS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./collection-list/collection-list.component').then(m => m.CollectionListComponent),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./collection-sheet/collection-sheet.component').then(m => m.CollectionSheetComponent),
  },
];
