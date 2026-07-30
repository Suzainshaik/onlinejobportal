import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-job-list',
  templateUrl: './job-list.component.html',
  styleUrls: ['./job-list.component.scss']
})
export class JobListComponent implements OnInit {
  jobs: any[] = [];

  async ngOnInit() {
    try {
      const res = await fetch('/api/jobs');
      this.jobs = await res.json();
    } catch (e) {
      console.error(e);
    }
  }
}
