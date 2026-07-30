export class JobService {
  list(): Promise<any> {
    return fetch('/api/jobs').then(r => r.json());
  }

  create(job: any, token?: string) {
    return fetch('/api/jobs', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify(job)
    }).then(r => r.json());
  }

  update(id: string, job: any, token?: string) {
    return fetch(`/api/jobs/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json', Authorization: token ? `Bearer ${token}` : '' },
      body: JSON.stringify(job)
    }).then(r => r.json());
  }

  get(params?: any) {
    const q = new URLSearchParams(params || {}).toString();
    return fetch('/api/jobs' + (q ? `?${q}` : '')).then(r => r.json());
  }
}
