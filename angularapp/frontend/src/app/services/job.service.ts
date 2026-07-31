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

  delete(id: string, token?: string) {
    return fetch(`/api/jobs/${id}`, {
      method: 'DELETE',
      headers: { Authorization: token ? `Bearer ${token}` : '' }
    }).then(r => {
      if (!r.ok) throw new Error('Delete failed');
      return r;
    });
  }

  get(params?: any) {
    const q = new URLSearchParams(params || {}).toString();
    return fetch('/api/jobs' + (q ? `?${q}` : '')).then(r => r.json());
  }

  getMine() {
    return fetch('/api/jobs/mine').then(r => r.json());
  }
}
