import { Component } from '@angular/core';

@Component({
  selector: 'app-resume-upload',
  templateUrl: './resume-upload.component.html',
  styleUrls: ['./resume-upload.component.scss']
})
export class ResumeUploadComponent {
  file: File | null = null;
  uploadedPath = '';
  error = '';

  private permittedExtensions = ['.pdf', '.doc', '.docx'];
  private maxSize = 5 * 1024 * 1024; // 5MB

  onFileChange(e: any) {
    this.error = '';
    const f: File = e.target.files[0];
    if (!f) { this.file = null; return; }

    const ext = f.name.substring(f.name.lastIndexOf('.')).toLowerCase();
    if (!this.permittedExtensions.includes(ext)) {
      this.error = 'Invalid file type. Allowed: .pdf, .doc, .docx';
      this.file = null;
      return;
    }
    if (f.size > this.maxSize) {
      this.error = 'File too large. Maximum allowed size is 5MB.';
      this.file = null;
      return;
    }

    this.file = f;
  }

  async upload() {
    this.error = '';
    if (!this.file) { this.error = 'No valid file selected.'; return; }
    const token = localStorage.getItem('token');
    const fd = new FormData();
    fd.append('file', this.file, this.file.name);
    try {
      const res = await fetch('/api/uploads/resume', { method: 'POST', headers: { Authorization: token ? `Bearer ${token}` : '' }, body: fd });
      if (!res.ok) {
        const txt = await res.text();
        this.error = `Upload failed: ${txt}`;
        return;
      }
      const data = await res.json();
      this.uploadedPath = data.path;
    } catch (e: any) { this.error = e?.message || 'Upload failed'; }
  }
}
