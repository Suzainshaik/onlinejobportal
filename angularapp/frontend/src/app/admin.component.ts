import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Router } from '@angular/router';
import { AuthService } from './services/auth.service';

interface PendingRecruiterRequest {
  userId: string;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  approvalStatus: string;
}

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, HttpClientModule],
  template: `
    <section class="animate-slide-up rounded-[1.75rem] border border-slate-800/70 bg-slate-900/90 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="flex flex-col gap-6 lg:flex-row lg:items-center lg:justify-between">
        <div>
          <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Admin panel</p>
          <h1 class="mt-2 text-3xl font-semibold text-white">Recruiter approval requests</h1>
          <p class="mt-3 text-slate-400">Review pending recruiter registrations and approve or reject them from the admin portal.</p>
        </div>
      </div>

      <div *ngIf="error" class="mt-6 rounded-2xl border border-rose-500/30 bg-rose-500/10 p-4 text-rose-200">{{ error }}</div>
      <div *ngIf="!isAdmin && !error" class="mt-6 rounded-2xl border border-slate-700/50 bg-slate-950/80 p-4 text-slate-300">You do not have permission to view this page.</div>

      <div *ngIf="isAdmin" class="mt-8">
        <div *ngIf="requests.length === 0" class="rounded-2xl border border-slate-700/60 bg-slate-950/80 p-6 text-slate-300">No pending recruiter requests.</div>

        <div *ngFor="let request of requests" class="mt-4 rounded-3xl border border-slate-800/80 bg-slate-950/90 p-6 shadow-lg shadow-slate-950/10">
          <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
            <div>
              <p class="text-sm uppercase tracking-[0.18em] text-sky-300">{{ request.username }}</p>
              <p class="mt-1 text-xl font-semibold text-white">{{ request.firstName }} {{ request.lastName }}</p>
              <p class="mt-2 text-slate-400">{{ request.email }}</p>
              <p class="mt-2 text-xs uppercase tracking-[0.18em] text-amber-300">Status: {{ request.approvalStatus }}</p>
            </div>
            <div class="flex flex-wrap gap-3">
              <button (click)="approve(request.userId)" class="rounded-full bg-emerald-500 px-5 py-3 text-sm font-semibold text-slate-950 transition hover:bg-emerald-400">Approve</button>
              <button (click)="reject(request.userId)" class="rounded-full border border-rose-500/70 bg-slate-900/95 px-5 py-3 text-sm font-semibold text-rose-200 transition hover:border-rose-400">Reject</button>
            </div>
          </div>
        </div>
      </div>
    </section>
  `
})
export class AdminComponent implements OnInit {
  requests: PendingRecruiterRequest[] = [];
  error = '';
  isAdmin = false;

  constructor(private http: HttpClient, private auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.isAdmin = this.auth.getRole() === 'SuperAdmin';
    if (!this.isAdmin) {
      return;
    }

    this.loadRequests();
  }

  loadRequests(): void {
    this.http.get<PendingRecruiterRequest[]>('/api/admin/pending-recruiters').subscribe({
      next: data => this.requests = data,
      error: () => this.error = 'Unable to load pending recruiter requests.'
    });
  }

  approve(userId: string): void {
    this.http.post(`/api/admin/approve-recruiter/${userId}`, {}).subscribe({
      next: () => this.loadRequests(),
      error: () => this.error = 'Failed to approve recruiter request.'
    });
  }

  reject(userId: string): void {
    this.http.post(`/api/admin/reject-recruiter/${userId}`, {}).subscribe({
      next: () => this.loadRequests(),
      error: () => this.error = 'Failed to reject recruiter request.'
    });
  }
}
