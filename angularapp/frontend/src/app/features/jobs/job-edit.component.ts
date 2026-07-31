import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { JobService } from '../../services/job.service';

@Component({
  selector: 'app-job-edit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './job-edit.component.html',
  styleUrls: ['./job-edit.component.scss']
})
export class JobEditComponent implements OnInit {
  job: any = {};
  title = '';
  description = '';
  location = '';
  employmentType = 'Full-time';
  status = 'Open';

  constructor(private route: ActivatedRoute, private jobService: JobService, private router: Router) {}

  ngOnInit() {
    const jobId = this.route.snapshot.paramMap.get('id');
    if (!jobId) {
      return;
    }

    this.jobService.getById(jobId).then((payload: any) => {
      if (payload) {
        this.job = payload;
        this.title = payload.title || payload.Title || '';
        this.description = payload.description || payload.Description || '';
        this.location = payload.location || payload.Location || '';
        this.employmentType = payload.employmentType || payload.EmploymentType || 'Full-time';
        this.status = payload.status || payload.Status || 'Open';
      }
    }).catch(() => {
      alert('Unable to load job details.');
    });
  }

  async save() {
    const id = this.job.jobId || this.job.JobId;
    try {
      await this.jobService.update(id, {
        jobId: id,
        recruiterId: this.job.recruiterId || this.job.RecruiterId,
        title: this.title,
        description: this.description,
        location: this.location,
        employmentType: this.employmentType,
        status: this.status
      });
      this.router.navigateByUrl('/jobs');
    } catch {
      alert('Unable to save the job.');
    }
  }
}
