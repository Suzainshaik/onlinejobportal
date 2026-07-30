# Recruitment Portal

This repository contains a scaffold for an enterprise-grade Online Recruitment and Job Application Portal.

Backend: ASP.NET Core (.NET 6)
Frontend: Angular 16 (skeleton)
Database: SQL Server (LocalDB / container)

Quick start (development):

1. Ensure a SQL Server instance is available and update the connection string in `dotnetapp/RecruitmentPortal.API/appsettings.json`.

2. Run the API (will listen on port 8080):

```bash
cd dotnetapp/RecruitmentPortal.API
dotnet restore
dotnet run
```

3. Frontend (skeleton):

```bash
cd angularapp/frontend
npm install
npm start   # starts simple static server on port 8081
```

Default seeded users will be added via the seeder which runs on startup.

Migrations
1. Install the EF Core tools if you don't have them:

```bash
dotnet tool install --global dotnet-ef
```

2. From the Persistence project, apply migrations (or let the API apply them on startup):

```bash
cd dotnetapp/RecruitmentPortal.Persistence
dotnet ef database update -s ../RecruitmentPortal.API
```

When running the API, the seeder will call `Database.Migrate()` and then seed default users if needed.
