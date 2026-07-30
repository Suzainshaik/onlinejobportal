import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="min-h-screen bg-slate-950 text-slate-100">
      <div class="pointer-events-none absolute inset-x-0 top-0 h-72 bg-[radial-gradient(circle_at_top,_rgba(56,189,248,0.16),_transparent_35%)]"></div>
      <header class="relative z-10 border-b border-slate-800/60 bg-slate-950/90 backdrop-blur-sm">
        <div class="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <a routerLink="/" class="text-xl font-semibold tracking-tight text-sky-300">Recruitment Portal</a>
          <nav class="flex flex-wrap items-center gap-4 text-sm text-slate-200">
            <a routerLink="/" class="transition hover:text-white">Home</a>
            <a routerLink="/jobs" class="transition hover:text-white">Jobs</a>
            <a routerLink="/dashboard" *ngIf="auth.isAuthenticated()" class="transition hover:text-white">Dashboard</a>
            <a routerLink="/admin" *ngIf="auth.isAuthenticated() && auth.getRole() === 'SuperAdmin'" class="transition hover:text-white">Admin</a>
            <a routerLink="/login" *ngIf="!auth.isAuthenticated()" class="transition hover:text-white">Login</a>
            <a routerLink="/register" *ngIf="!auth.isAuthenticated()" class="transition hover:text-white">Register</a>
            <button *ngIf="auth.isAuthenticated()" (click)="logout()" class="rounded-full border border-slate-700/70 bg-slate-900/90 px-4 py-2 text-sm text-slate-100 transition hover:border-sky-400 hover:text-white">Logout</button>
          </nav>
        </div>
      </header>
      <main class="relative z-10 py-10">
        <div class="mx-auto max-w-6xl px-6">
          <router-outlet></router-outlet>
        </div>
      </main>
    </div>
  `
})
export class AppComponent {
  constructor(public auth: AuthService, private router: Router) {}

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/');
  }
}
