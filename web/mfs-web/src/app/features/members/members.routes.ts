import { Routes } from '@angular/router';

export const MEMBERS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./member-list/member-list.component').then(m => m.MemberListComponent),
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./member-form/member-form.component').then(m => m.MemberFormComponent),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./member-detail/member-detail.component').then(m => m.MemberDetailComponent),
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./member-form/member-form.component').then(m => m.MemberFormComponent),
  },
];
