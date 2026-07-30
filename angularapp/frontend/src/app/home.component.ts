import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="max-w-4xl mx-auto p-6">
      <h1 class="text-3xl font-bold">Recruitment Portal</h1>
      <p class="mt-2 text-slate-400">Welcome — browse jobs or sign in.</p>
      <div class="mt-4 flex gap-3">
        <a routerLink="/jobs" class="px-4 py-2 bg-sky-500 rounded">Browse Jobs</a>
        <a routerLink="/login" class="px-4 py-2 border rounded">Login</a>
      </div>
    </div>
  `
})
export class HomeComponent {}
