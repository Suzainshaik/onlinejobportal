import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule, HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule, HttpClientModule],
  template: `
    <div class="max-w-4xl mx-auto p-6">
      <h2 class="text-2xl font-semibold">Jobs</h2>
      <div *ngIf="jobs?.length; else empty" class="mt-4 grid gap-4">
        <div *ngFor="let j of jobs" class="p-4 bg-slate-900 rounded">
          <h3 class="font-semibold">{{j.title}}</h3>
          <p class="text-slate-400">{{j.description}}</p>
        </div>
      </div>
      <ng-template #empty><p class="text-slate-400 mt-4">No jobs found.</p></ng-template>
    </div>
  `
})
export class JobsComponent implements OnInit {
  jobs: any[] = [];
  constructor(private http: HttpClient) {}
  ngOnInit(){ this.http.get('/api/jobs').subscribe((r:any)=> this.jobs = r.items || r, ()=> this.jobs = []); }
}
