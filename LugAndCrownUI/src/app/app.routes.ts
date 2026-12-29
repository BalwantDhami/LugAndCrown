import { Routes } from '@angular/router';
import { LoginComponent } from './features/auth/login.component';
import { HomeDashboardComponent } from './home-dashboard/home-dashboard.component';

export const routes: Routes = [
  { path: '', component: HomeDashboardComponent },
  { path: 'home-dashboard', component: HomeDashboardComponent },
  { path: 'login', component: LoginComponent }
];
