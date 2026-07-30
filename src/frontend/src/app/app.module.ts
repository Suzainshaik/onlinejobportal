import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';

import { AppComponent } from './app.component';
import { LoginComponent } from './features/auth/login.component';
import { JobListComponent } from './features/jobs/job-list.component';
import { JobCreateComponent } from './features/jobs/job-create.component';
import { ResumeUploadComponent } from './features/applications/resume-upload.component';
import { JobEditComponent } from './features/jobs/job-edit.component';
import { JwtInterceptor } from './core/interceptors/jwt.interceptor';

@NgModule({
  declarations: [AppComponent, LoginComponent, JobListComponent, JobCreateComponent, ResumeUploadComponent, JobEditComponent],
  imports: [BrowserModule, FormsModule, ReactiveFormsModule, HttpClientModule],
  providers: [{ provide: HTTP_INTERCEPTORS, useClass: JwtInterceptor, multi: true }],
  bootstrap: [AppComponent]
})
export class AppModule { }
