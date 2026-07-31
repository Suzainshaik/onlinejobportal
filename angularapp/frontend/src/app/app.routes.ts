import { Routes } from '@angular/router';
import { HomeComponent } from './home.component';
import { JobsComponent } from './jobs.component';
import { LoginComponent } from './login.component';
import { RegisterComponent } from './register.component';
import { DashboardComponent } from './dashboard.component';
import { AdminComponent } from './admin.component';
import { JobCreateComponent } from './features/jobs/job-create.component';
import { JobEditComponent } from './features/jobs/job-edit.component';
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'jobs', component: JobsComponent },
  { path: 'jobs/create', component: JobCreateComponent, canActivate: [RoleGuard], data: { roles: ['Recruiter'] } },
  { path: 'jobs/:id/edit', component: JobEditComponent, canActivate: [RoleGuard], data: { roles: ['Recruiter'] } },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
  { path: 'admin', component: AdminComponent, canActivate: [RoleGuard], data: { roles: ['SuperAdmin'] } },
  { path: '**', redirectTo: '' }
];
