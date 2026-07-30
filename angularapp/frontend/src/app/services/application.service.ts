export class ApplicationService {
  apply(application: any, token?: string) {
    return fetch('/api/applications', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify(application)
    }).then(r => r.json());
  }

  applyWithResume(application: any, resumePath: string, token?: string) {
    const payload = { ...application, resumePath };
    return fetch('/api/applications', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify(payload)
    }).then(r => r.json());
  }

  uploadResume(file: File, token?: string) {
    const fd = new FormData();
    fd.append('file', file, file.name);
    return fetch('/api/uploads/resume', {
      method: 'POST',
      headers: { Authorization: token ? `Bearer ${token}` : '' },
      body: fd
    }).then(r => r.json());
  }
}
