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
    <div class="max-w-md mx-auto p-6">
      <h2 class="text-xl font-semibold">Sign in</h2>
      <input [(ngModel)]="username" placeholder="Username" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="password" type="password" placeholder="Password" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <button (click)="submit()" class="mt-3 px-4 py-2 bg-sky-500 rounded">Login</button>
    </div>
  `
})
export class LoginComponent{
  username=''; password='';
  constructor(private http: HttpClient, private router: Router){ }
  submit(){ this.http.post('/api/auth/login',{ username:this.username, password:this.password}).subscribe((r:any)=>{ localStorage.setItem('token', r.token); this.router.navigateByUrl('/'); }, e=> alert(e?.message||'Login failed')); }
}
