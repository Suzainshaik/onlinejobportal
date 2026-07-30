import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-job-edit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './job-edit.component.html',
  styleUrls: ['./job-edit.component.scss']
})
export class JobEditComponent implements OnInit {
  @Input() job: any;
  title = '';
  description = '';

  ngOnInit() {
    if (this.job) {
      this.title = this.job.title || this.job.Title || '';
      this.description = this.job.description || this.job.Description || '';
    }
  }

  async save() {
    const token = localStorage.getItem('token');
    const id = this.job.jobId || this.job.JobId;
    await fetch(`/api/jobs/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify({ jobId: id, recruiterId: this.job.recruiterId || this.job.RecruiterId, title: this.title, description: this.description, status: this.job.status || this.job.Status })
    });
  }
}
