import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { JobService } from '../../services/job.service';

@Component({
  selector: 'app-job-create',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './job-create.component.html',
  styleUrls: ['./job-create.component.scss']
})
export class JobCreateComponent {
  title = '';
  description = '';
  location = '';
  employmentType = 'Full-time';

  constructor(private jobService: JobService, private router: Router) {}

  async create() {
    try {
      await this.jobService.create({ title: this.title, description: this.description, location: this.location, employmentType: this.employmentType, status: 'Open' });
      this.router.navigateByUrl('/jobs');
    } catch (error) {
      alert('Unable to create job posting. Please try again.');
    }
  }
}
