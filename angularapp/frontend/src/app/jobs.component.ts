import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule, HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule, HttpClientModule],
  template: `
    <section class="animate-fade-in rounded-[1.75rem] border border-slate-800/70 bg-slate-900/80 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p class="text-sm font-semibold uppercase tracking-[0.24em] text-sky-300">Current openings</p>
          <h1 class="mt-2 text-3xl font-semibold text-white">Find your next opportunity</h1>
        </div>
        <div class="rounded-full bg-slate-950/80 px-4 py-2 text-sm text-slate-300">Live roles updated in real time</div>
      </div>
      <div *ngIf="jobs?.length; else empty" class="mt-6 grid gap-5 lg:grid-cols-2">
        <article *ngFor="let j of jobs" class="card p-6 transition hover:shadow-cyan-500/20">
          <span class="inline-flex rounded-full bg-sky-500/10 px-3 py-1 text-xs font-semibold uppercase tracking-[0.2em] text-sky-300">Open role</span>
          <h2 class="mt-4 text-xl font-semibold text-white">{{ j.title }}</h2>
          <p class="mt-3 text-slate-400 line-clamp-3">{{ j.description }}</p>
          <div class="mt-5 flex flex-wrap items-center gap-3 text-sm text-slate-400">
            <span class="rounded-full border border-slate-700/80 px-3 py-1">{{ j.location || 'Remote' }}</span>
            <span class="rounded-full border border-slate-700/80 px-3 py-1">{{ j.type || 'Full-time' }}</span>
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
  constructor(private http: HttpClient) {}
  ngOnInit(){ this.http.get('/api/jobs').subscribe((r:any)=> this.jobs = r.items || r, ()=> this.jobs = []); }
}
