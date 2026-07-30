import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, HttpClientModule, FormsModule],
  template: `
    <section class="mx-auto max-w-2xl animate-slide-up rounded-[1.75rem] border border-slate-800/75 bg-slate-900/90 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="mb-6">
        <p class="text-sm uppercase tracking-[0.24em] text-fuchsia-300">New account</p>
        <h1 class="mt-3 text-3xl font-semibold text-white">Create your candidate profile</h1>
        <p class="mt-2 text-slate-400">Register quickly and start applying to the latest roles in a few clicks.</p>
      </div>
      <div class="grid gap-4 sm:grid-cols-2">
        <div>
          <label class="block text-sm font-medium text-slate-300">First name</label>
          <input [(ngModel)]="firstName" placeholder="First name" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-500/20" />
        </div>
        <div>
          <label class="block text-sm font-medium text-slate-300">Last name</label>
          <input [(ngModel)]="lastName" placeholder="Last name" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-fuchsia-400 focus:ring-2 focus:ring-fuchsia-500/20" />
        </div>
      </div>
      <div class="mt-4 grid gap-4 sm:grid-cols-2">
        <div>
          <label class="block text-sm font-medium text-slate-300">Username</label>
          <input [(ngModel)]="username" placeholder="Username" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-500/20" />
        </div>
        <div>
          <label class="block text-sm font-medium text-slate-300">Email</label>
          <input [(ngModel)]="email" type="email" placeholder="Email" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-fuchsia-400 focus:ring-2 focus:ring-fuchsia-500/20" />
        </div>
      </div>
      <div class="mt-4 grid gap-4 sm:grid-cols-2">
        <div>
          <label class="block text-sm font-medium text-slate-300">Password</label>
          <input [(ngModel)]="password" type="password" placeholder="Password" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-500/20" />
        </div>
        <div>
          <label class="block text-sm font-medium text-slate-300">Role</label>
          <select [(ngModel)]="role" class="input-glow mt-2 w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-fuchsia-400 focus:ring-2 focus:ring-fuchsia-500/20">
            <option *ngFor="let option of roles" [value]="option">{{ option }}</option>
          </select>
          <p *ngIf="role === 'Recruiter'" class="mt-2 text-xs text-slate-400">Recruiter accounts require admin approval before recruiter access is enabled.</p>
        </div>
      </div>
      <button (click)="submit()" class="mt-8 w-full rounded-full bg-gradient-to-r from-fuchsia-500 to-sky-500 px-6 py-3 text-sm font-semibold text-white shadow-lg shadow-fuchsia-500/20 transition hover:-translate-y-0.5 hover:shadow-fuchsia-500/30">Register</button>
    </section>
  `
})
export class RegisterComponent{
  roles = ['Candidate', 'Recruiter'];
  firstName=''; lastName=''; username=''; email=''; password=''; role='Candidate';
  constructor(private http: HttpClient, private router: Router){}
  submit(){ const body={ username:this.username,email:this.email,password:this.password,firstName:this.firstName,lastName:this.lastName,role:this.role}; this.http.post('/api/auth/register', body).subscribe(()=>{ alert('Registered'); this.router.navigateByUrl('/login'); }, e=> alert(e?.error?.details ?? e?.error ?? e?.message || 'Register failed')); }
}
