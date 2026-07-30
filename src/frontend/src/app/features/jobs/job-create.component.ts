import { Component } from '@angular/core';

@Component({
  selector: 'app-job-create',
  templateUrl: './job-create.component.html',
  styleUrls: ['./job-create.component.scss']
})
export class JobCreateComponent {
  title = '';
  description = '';
  location = '';

  async create() {
    const token = localStorage.getItem('token');
    await fetch('/api/jobs', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify({ title: this.title, description: this.description, location: this.location })
    });
  }
}
