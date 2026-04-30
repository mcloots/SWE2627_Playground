import { Routes } from '@angular/router';
import { HomePage } from './features/home/home-page';
import { HealthPage } from './features/health/health-page';
import { CreateUserFromIdentity } from './features/users/create-user-from-identity/create-user-from-identity';

export const routes: Routes = [
  {
    path: '',
    component: HomePage,
    title: 'ITF Pulse',
  },
  {
    path: 'health',
    component: HealthPage,
    title: 'Health',
  },
  {
    path: 'users/create-from-identity',
    component: CreateUserFromIdentity,
    title: 'Create User From Identity'
  },
  {
    path: '**',
    redirectTo: '',
  },
];
