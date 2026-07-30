import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="max-w-4xl mx-auto p-6">
      <h2 class="text-2xl font-semibold">Dashboard</h2>
      <p class="text-slate-400">Role specific views are available here.</p>
      <div class="mt-4">
        <button (click)="logout()" class="px-3 py-2 bg-rose-600 rounded">Logout</button>
      </div>
    </div>
  `
})
export class DashboardComponent{
  constructor(private router: Router) {}
  logout(){ localStorage.removeItem('token'); this.router.navigateByUrl('/'); }
}
