import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <section class="animate-slide-up rounded-[1.75rem] border border-slate-800/70 bg-slate-900/90 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="flex flex-col gap-6 lg:flex-row lg:items-center lg:justify-between">
        <div>
          <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Dashboard</p>
          <h1 class="mt-2 text-3xl font-semibold text-white">Your talent pipeline</h1>
        </div>
        <button (click)="logout()" class="inline-flex items-center justify-center rounded-full bg-gradient-to-r from-rose-500 to-orange-500 px-5 py-3 text-sm font-semibold text-white shadow-lg shadow-rose-500/20 transition hover:-translate-y-0.5">Logout</button>
      </div>
      <div class="mt-8 grid gap-5 lg:grid-cols-3">
        <div class="card p-5">
          <p class="text-sm uppercase tracking-[0.24em] text-sky-300">Applications</p>
          <p class="mt-4 text-4xl font-semibold text-white">128</p>
          <p class="mt-2 text-slate-400">Review candidate progress and stay on top of pending offers.</p>
        </div>
        <div class="card p-5">
          <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">Open jobs</p>
          <p class="mt-4 text-4xl font-semibold text-white">24</p>
          <p class="mt-2 text-slate-400">Manage live role postings and adjust hiring priorities.</p>
        </div>
        <div class="card p-5">
          <p class="text-sm uppercase tracking-[0.24em] text-emerald-300">Feedback</p>
          <p class="mt-4 text-4xl font-semibold text-white">9.4/10</p>
          <p class="mt-2 text-slate-400">See how candidates and recruiters rate the hiring experience.</p>
        </div>
      </div>
    </section>
  `
})
export class DashboardComponent{
  constructor(private router: Router) {}
  logout(){ localStorage.removeItem('token'); this.router.navigateByUrl('/'); }
}
