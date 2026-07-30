import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <section class="rounded-[2rem] border border-slate-800/70 bg-slate-900/70 p-10 shadow-2xl shadow-slate-950/40 backdrop-blur-xl animate-fade-in">
      <div class="grid gap-10 lg:grid-cols-[1.1fr_0.9fr] lg:items-center">
        <div>
          <p class="mb-4 inline-flex rounded-full bg-sky-500/20 px-4 py-2 text-sm font-semibold text-sky-200">Enterprise recruiting made modern</p>
          <h1 class="text-4xl font-semibold text-white sm:text-5xl">Hire smarter, faster, and with confidence.</h1>
          <p class="mt-6 max-w-xl text-slate-300">A professional recruitment portal for candidates, recruiters, and admins with secure token-based access and role-aware workflows.</p>
          <div class="mt-8 flex flex-wrap gap-4">
            <a routerLink="/jobs" class="inline-flex items-center justify-center rounded-full bg-gradient-to-r from-sky-500 to-fuchsia-500 px-6 py-3 text-sm font-semibold text-white shadow-lg shadow-sky-500/20 transition hover:-translate-y-1 hover:shadow-sky-500/30">Explore jobs</a>
            <a routerLink="/register" class="inline-flex items-center justify-center rounded-full border border-slate-700 bg-slate-950/90 px-6 py-3 text-sm font-semibold text-slate-100 transition hover:border-sky-400 hover:text-white">Create account</a>
          </div>
        </div>
        <div class="space-y-5">
          <div class="card overflow-hidden p-6">
            <p class="text-sm uppercase tracking-[0.18em] text-sky-300">Candidate dashboard</p>
            <h2 class="mt-3 text-2xl font-semibold text-white">Track applications in one place</h2>
            <p class="mt-3 text-slate-400">Submit resumes, monitor status, and discover the roles that match your career goals.</p>
          </div>
          <div class="card overflow-hidden p-6">
            <p class="text-sm uppercase tracking-[0.18em] text-fuchsia-300">Recruiter tools</p>
            <h2 class="mt-3 text-2xl font-semibold text-white">Manage roles with ease</h2>
            <p class="mt-3 text-slate-400">Create job postings, review applicants, and collaborate with hiring teams.</p>
          </div>
        </div>
      </div>
    </section>
  `
})
export class HomeComponent {}
