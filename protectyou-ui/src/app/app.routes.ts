import { Routes } from '@angular/router';
import { ClaimsDashboardComponent } from './pages/claims-dashboard/claims-dashboard.component';

export const routes: Routes = [
  {
    path: '',
    component: ClaimsDashboardComponent
  },
  {
    path: '**',
    redirectTo: ''
  }
];