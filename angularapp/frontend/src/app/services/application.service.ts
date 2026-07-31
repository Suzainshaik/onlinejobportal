import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ApplicationService {
  constructor(private http: HttpClient) {}

  apply(application: any): Promise<any> {
    return firstValueFrom(this.http.post('/api/applications', application));
  }

  applyWithResume(application: any, resumePath: string): Promise<any> {
    const payload = { ...application, resumePath };
    return firstValueFrom(this.http.post('/api/applications', payload));
  }

  uploadResume(file: File): Promise<any> {
    const fd = new FormData();
    fd.append('file', file, file.name);
    return firstValueFrom(this.http.post('/api/uploads/resume', fd));
  }
}
