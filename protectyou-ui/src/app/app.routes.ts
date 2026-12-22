import { Routes } from '@angular/router';
import { ClaimsDashboardComponent } from './pages/claims-dashboard/claims-dashboard.component';

export const routes: Routes = [
  {
    path: '',
    component: ClaimsDashboardComponent
  },
    {
    path: 'claims/:id',
    loadComponent: () =>
      import('./pages/claim-details/claim-details.component')
        .then(m => m.ClaimDetailsComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];