import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from './services/auth.service';
import { ApplicationService } from './services/application.service';
import { JobService } from './services/job.service';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule, HttpClientModule, RouterModule],
  template: `
    <section class="animate-fade-in rounded-[1.75rem] border border-slate-800/70 bg-slate-900/80 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p class="text-sm font-semibold uppercase tracking-[0.24em] text-sky-300">Current openings</p>
          <h1 class="mt-2 text-3xl font-semibold text-white">Find your next opportunity</h1>
          <p class="mt-2 text-slate-400">Browse roles, apply as a candidate, or manage your own jobs if you are a recruiter.</p>
        </div>
        <div class="flex flex-wrap items-center gap-3">
          <a *ngIf="canRecruiter" routerLink="/jobs/create" class="rounded-full bg-emerald-500 px-5 py-3 text-sm font-semibold text-slate-950 transition hover:bg-emerald-400">Post new job</a>
          <span class="rounded-full bg-slate-950/80 px-4 py-2 text-sm text-slate-300">Live roles updated in real time</span>
        </div>
      </div>

      <div *ngIf="error" class="mt-6 rounded-2xl border border-rose-500/30 bg-rose-500/10 p-4 text-rose-200">{{ error }}</div>

      <div *ngIf="jobs?.length; else empty" class="mt-6 grid gap-5 lg:grid-cols-2">
        <article *ngFor="let j of jobs" class="card p-6 transition hover:shadow-cyan-500/20">
          <div class="flex flex-wrap items-center justify-between gap-3">
            <span class="inline-flex rounded-full bg-sky-500/10 px-3 py-1 text-xs font-semibold uppercase tracking-[0.2em] text-sky-300">{{ j.status || 'Open' }}</span>
            <span class="text-xs uppercase tracking-[0.18em] text-slate-500">{{ j.recruiterId === currentUserId ? 'Posted by you' : 'Posted by recruiter' }}</span>
          </div>
          <h2 class="mt-4 text-xl font-semibold text-white">{{ j.title }}</h2>
          <p class="mt-3 text-slate-400 line-clamp-3">{{ j.description }}</p>
          <div class="mt-5 flex flex-wrap items-center gap-3 text-sm text-slate-400">
            <span class="rounded-full border border-slate-700/80 px-3 py-1">{{ j.location || 'Remote' }}</span>
            <span class="rounded-full border border-slate-700/80 px-3 py-1">{{ j.employmentType || 'Full-time' }}</span>
          </div>
          <div class="mt-5 flex flex-wrap gap-3">
            <button *ngIf="canCandidate && (j.status || 'Open').toLowerCase() === 'open'" (click)="apply(j)" class="rounded-full bg-fuchsia-500 px-5 py-3 text-sm font-semibold text-white transition hover:bg-fuchsia-400">Apply</button>
            <a *ngIf="canRecruiter && j.recruiterId === currentUserId" [routerLink]="['/jobs', j.jobId, 'edit']" class="rounded-full border border-slate-700 bg-slate-900 px-5 py-3 text-sm font-semibold text-slate-100 transition hover:border-slate-500">Edit</a>
            <button *ngIf="canRecruiter && j.recruiterId === currentUserId" (click)="deleteJob(j.jobId)" class="rounded-full border border-rose-500 bg-slate-900 px-5 py-3 text-sm font-semibold text-rose-200 transition hover:border-rose-400">Delete</button>
          </div>
        </article>
      </div>

      <ng-template #empty>
        <div class="mt-6 rounded-3xl border border-dashed border-slate-700/70 bg-slate-950/80 p-8 text-center text-slate-400">No jobs available right now. Check back shortly for new opportunities.</div>
      </ng-template>
    </section>
  `
})
export class JobsComponent implements OnInit {
  jobs: any[] = [];
  error = '';
  canRecruiter = false;
  canCandidate = false;
  currentUserId = '';

  constructor(
    private http: HttpClient,
    private router: Router,
    private auth: AuthService,
    private jobService: JobService,
    private applicationService: ApplicationService
  ) {}

  ngOnInit() {
    this.canRecruiter = this.auth.getRole() === 'Recruiter';
    this.canCandidate = this.auth.getRole() === 'Candidate';
    this.currentUserId = this.auth.getUserId() || '';
    this.loadJobs();
  }

  loadJobs() {
    this.jobService.get().then((response: any) => {
      this.jobs = response.items || response;
    }).catch(() => {
      this.error = 'Unable to load jobs. Please refresh the page.';
      this.jobs = [];
    });
  }

  apply(job: any) {
    const candidateId = this.auth.getUserId();
    if (!candidateId) {
      this.error = 'You must be signed in as a candidate to apply.';
      return;
    }

    this.applicationService.apply({ jobId: job.jobId || job.JobId, candidateId, status: 'Pending' })
      .then(() => {
        alert('Application submitted successfully.');
      })
      .catch(() => {
        this.error = 'Failed to submit application. Please try again.';
      });
  }

  deleteJob(jobId: string) {
    if (!confirm('Delete this job posting?')) {
      return;
    }

    this.jobService.delete(jobId).then(() => {
      this.loadJobs();
    }).catch(() => {
      this.error = 'Failed to delete the job posting.';
    });
  }
}
