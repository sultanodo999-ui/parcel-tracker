import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'parcels' },
  {
    path: 'parcels',
    loadComponent: () => import('./parcels/parcel-list/parcel-list').then((m) => m.ParcelList),
    title: 'Посылки',
  },
  {
    path: 'parcels/new',
    loadComponent: () => import('./parcels/parcel-form/parcel-form').then((m) => m.ParcelForm),
    title: 'Новая посылка',
  },
  {
    path: 'parcels/:id/edit',
    loadComponent: () => import('./parcels/parcel-form/parcel-form').then((m) => m.ParcelForm),
    title: 'Редактирование посылки',
  },
  { path: '**', redirectTo: 'parcels' },
];
