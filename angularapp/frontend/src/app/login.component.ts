import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, HttpClientModule, FormsModule],
  template: `
    <section class="mx-auto max-w-md animate-slide-up rounded-[1.75rem] border border-slate-800/75 bg-slate-900/90 p-8 shadow-2xl shadow-slate-950/40 backdrop-blur-xl">
      <div class="mb-6">
        <p class="text-sm uppercase tracking-[0.24em] text-sky-400">Member sign in</p>
        <h1 class="mt-3 text-3xl font-semibold text-white">Welcome back</h1>
        <p class="mt-2 text-slate-400">Log in to access candidate and recruiter tools with secure authentication.</p>
      </div>
      <div class="space-y-4">
        <label class="block text-sm font-medium text-slate-300">Username</label>
        <input [(ngModel)]="username" placeholder="Username or email" class="input-glow w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-sky-400 focus:ring-2 focus:ring-sky-500/20" />
        <label class="block text-sm font-medium text-slate-300">Password</label>
        <input [(ngModel)]="password" type="password" placeholder="Password" class="input-glow w-full rounded-2xl border border-slate-700 bg-slate-950/90 px-4 py-3 text-slate-100 outline-none transition focus:border-fuchsia-400 focus:ring-2 focus:ring-fuchsia-500/20" />
      </div>
      <button (click)="submit()" class="mt-6 w-full rounded-full bg-gradient-to-r from-sky-500 to-fuchsia-500 px-6 py-3 text-sm font-semibold text-white shadow-lg shadow-sky-500/20 transition hover:-translate-y-0.5 hover:shadow-sky-500/30">Login</button>
    </section>
  `
})
export class LoginComponent{
  username=''; password='';
  constructor(private http: HttpClient, private router: Router){ }
  submit(){ this.http.post('/api/auth/login',{ username:this.username, password:this.password}).subscribe((r:any)=>{ localStorage.setItem('token', r.token); this.router.navigateByUrl('/'); }, e=> alert(e?.message||'Login failed')); }
}
