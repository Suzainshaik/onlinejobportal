import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Router } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, HttpClientModule],
  template: `
    <section class="animate-slide-up rounded-[1.75rem] border border-slate-800/70 bg-slate-900/90 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="flex flex-col gap-6 lg:flex-row lg:items-center lg:justify-between">
        <div>
          <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Dashboard</p>
          <h1 class="mt-2 text-3xl font-semibold text-white">{{ roleLabel }} dashboard</h1>
          <p class="mt-3 text-slate-400">A role-aware view of your hiring and application activity.</p>
        </div>
        <button (click)="logout()" class="inline-flex items-center justify-center rounded-full bg-gradient-to-r from-rose-500 to-orange-500 px-5 py-3 text-sm font-semibold text-white shadow-lg shadow-rose-500/20 transition hover:-translate-y-0.5">Logout</button>
      </div>

      <div *ngIf="loading" class="mt-8 rounded-3xl border border-slate-700/70 bg-slate-950/80 p-8 text-slate-400 text-center">Loading dashboard...</div>
      <div *ngIf="error" class="mt-8 rounded-3xl border border-rose-500/30 bg-rose-500/10 p-6 text-rose-200">{{ error }}</div>

      <div *ngIf="stats && !loading && !error" class="mt-8 grid gap-5 lg:grid-cols-3">
        <ng-container *ngIf="role === 'SuperAdmin'">
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Users</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.totalUsers }}</p>
            <p class="mt-2 text-slate-400">Total registered candidates and recruiters.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Recruiters</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.totalRecruiters }}</p>
            <p class="mt-2 text-slate-400">Active recruiter accounts on the portal.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Applications</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.totalApplications }}</p>
            <p class="mt-2 text-slate-400">Total applications submitted by candidates.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Open jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.activeJobs }}</p>
            <p class="mt-2 text-slate-400">Open job postings currently visible to candidates.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Closed jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.closedJobs }}</p>
            <p class="mt-2 text-slate-400">Roles that have been filled or archived.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Candidates</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.totalCandidates }}</p>
            <p class="mt-2 text-slate-400">Registered job seekers on the platform.</p>
          </div>
          <div class="card col-span-3 p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-rose-300">Admin actions</p>
            <p class="mt-4 text-white">Review pending recruiter requests and approve or reject registration.</p>
            <a routerLink="/admin" class="mt-4 inline-flex rounded-full bg-slate-800 px-5 py-3 text-sm font-semibold text-white transition hover:bg-slate-700">Review recruiter approvals</a>
          </div>
        </ng-container>
        <ng-container *ngIf="role === 'Recruiter'">
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Active jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.activeJobs }}</p>
            <p class="mt-2 text-slate-400">Jobs currently open for applications.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Closed jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.closedJobs }}</p>
            <p class="mt-2 text-slate-400">Recruiter roles that are no longer accepting applicants.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Applications</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.applications }}</p>
            <p class="mt-2 text-slate-400">All candidate applications across your job listings.</p>
          </div>
          <div class="card col-span-3 p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Job management</p>
            <p class="mt-4 text-white">Create, edit, update and delete the jobs you own from a dedicated recruiter workflow.</p>
            <a routerLink="/jobs/create" class="mt-4 inline-flex rounded-full bg-emerald-500 px-5 py-3 text-sm font-semibold text-slate-950 transition hover:bg-emerald-400">Post a new job</a>
            <a routerLink="/jobs" class="mt-4 ml-4 inline-flex rounded-full border border-slate-700 bg-slate-900 px-5 py-3 text-sm font-semibold text-white transition hover:border-slate-500">Manage my jobs</a>
          </div>
        </ng-container>
        <ng-container *ngIf="role === 'Candidate'">
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Applied jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.appliedJobs }}</p>
            <p class="mt-2 text-slate-400">Positions you’ve applied to with your candidate profile.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Interviews scheduled</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.interviewsScheduled }}</p>
            <p class="mt-2 text-slate-400">Upcoming interview rounds booked for your applications.</p>
          </div>
          <div class="card col-span-3 p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Find roles</p>
            <p class="mt-4 text-white">Browse open jobs and apply directly from the jobs list.</p>
            <a routerLink="/jobs" class="mt-4 inline-flex rounded-full bg-sky-500 px-5 py-3 text-sm font-semibold text-white transition hover:bg-sky-400">Browse open jobs</a>
          </div>
        </ng-container>

        <ng-container *ngIf="role === 'Recruiter'">
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Active jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.activeJobs }}</p>
            <p class="mt-2 text-slate-400">Jobs currently open for applications.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Closed jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.closedJobs }}</p>
            <p class="mt-2 text-slate-400">Recruiter roles that are no longer accepting applicants.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Applications</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.applications }}</p>
            <p class="mt-2 text-slate-400">All candidate applications across your job listings.</p>
          </div>
        </ng-container>

        <ng-container *ngIf="role === 'Candidate'">
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Applied jobs</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.appliedJobs }}</p>
            <p class="mt-2 text-slate-400">Positions you’ve applied to with your candidate profile.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Interviews scheduled</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.interviewsScheduled }}</p>
            <p class="mt-2 text-slate-400">Upcoming interview rounds booked for your applications.</p>
          </div>
          <div class="card p-5">
            <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Status</p>
            <p class="mt-4 text-4xl font-semibold text-white">{{ stats.appliedJobs > 0 ? 'Active' : 'Getting started' }}</p>
            <p class="mt-2 text-slate-400">Track your application progress and next steps.</p>
          </div>
        </ng-container>
      </div>
    </section>
  `
})
export class DashboardComponent implements OnInit {
  role = 'Candidate';
  roleLabel = 'Candidate';
  stats: any = null;
  loading = true;
  error = '';

  constructor(private http: HttpClient, private auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.role = this.auth.getRole() || 'Candidate';
    this.roleLabel = this.role === 'SuperAdmin' ? 'Super Admin' : this.role;
    const endpoint = this.getEndpointForRole();

    this.http.get(endpoint).subscribe({
      next: data => {
        this.stats = data;
        this.loading = false;
      },
      error: () => {
        this.error = 'Unable to load dashboard metrics. Please refresh or try again later.';
        this.loading = false;
      }
    });
  }

  getEndpointForRole(): string {
    if (this.role === 'SuperAdmin') return '/api/dashboard/admin';
    if (this.role === 'Recruiter') return '/api/dashboard/recruiter';
    return '/api/dashboard/candidate';
  }

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/');
  }
}
