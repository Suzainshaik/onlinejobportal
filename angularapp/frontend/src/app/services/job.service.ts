import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class JobService {
  constructor(private http: HttpClient) {}

  list(): Promise<any> {
    return firstValueFrom(this.http.get('/api/jobs'));
  }

  create(job: any): Promise<any> {
    return firstValueFrom(this.http.post('/api/jobs', job));
  }

  update(id: string, job: any): Promise<any> {
    return firstValueFrom(this.http.put(`/api/jobs/${id}`, job));
  }

  delete(id: string): Promise<any> {
    return firstValueFrom(this.http.delete(`/api/jobs/${id}`));
  }

  get(params?: any): Promise<any> {
    const q = new URLSearchParams(params || {}).toString();
    return firstValueFrom(this.http.get('/api/jobs' + (q ? `?${q}` : '')));
  }

  getById(id: string): Promise<any> {
    return firstValueFrom(this.http.get(`/api/jobs/${id}`));
  }

  getMine(): Promise<any> {
    return firstValueFrom(this.http.get('/api/jobs/mine'));
  }
}
