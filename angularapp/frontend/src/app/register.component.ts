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
    <div class="max-w-lg mx-auto p-6">
      <h2 class="text-xl font-semibold">Register</h2>
      <input [(ngModel)]="firstName" placeholder="First name" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="lastName" placeholder="Last name" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="username" placeholder="Username" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="email" placeholder="Email" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="password" type="password" placeholder="Password" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <input [(ngModel)]="role" placeholder="Role (optional)" class="w-full p-2 mt-3 rounded bg-slate-950" />
      <button (click)="submit()" class="mt-3 px-4 py-2 bg-slate-800 rounded">Register</button>
    </div>
  `
})
export class RegisterComponent{
  firstName=''; lastName=''; username=''; email=''; password=''; role='';
  constructor(private http: HttpClient, private router: Router){}
  submit(){ const body={ username:this.username,email:this.email,password:this.password,firstName:this.firstName,lastName:this.lastName,role:this.role}; this.http.post('/api/auth/register', body).subscribe(()=>{ alert('Registered'); this.router.navigateByUrl('/login'); }, e=> alert(e?.message||'Register failed')); }
}
