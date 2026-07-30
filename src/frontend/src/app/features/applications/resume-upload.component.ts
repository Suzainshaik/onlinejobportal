import { Component } from '@angular/core';

@Component({
  selector: 'app-resume-upload',
  templateUrl: './resume-upload.component.html',
  styleUrls: ['./resume-upload.component.scss']
})
export class ResumeUploadComponent {
  file: File | null = null;
  uploadedPath = '';

  onFileChange(e: any) { this.file = e.target.files[0]; }

  async upload() {
    if (!this.file) return;
    const token = localStorage.getItem('token');
    const fd = new FormData();
    fd.append('file', this.file, this.file.name);
    try {
      const res = await fetch('/api/uploads/resume', { method: 'POST', headers: { Authorization: token ? `Bearer ${token}` : '' }, body: fd });
      const data = await res.json();
      this.uploadedPath = data.path;
    } catch (e) { console.error(e); }
  }
}
