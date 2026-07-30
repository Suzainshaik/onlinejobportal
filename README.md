# Recruitment Portal

This repository contains a scaffold for an enterprise-grade Online Recruitment and Job Application Portal.

Backend: ASP.NET Core (.NET 6)
Frontend: Angular 16 (skeleton)
Database: SQL Server (LocalDB / container)

Quick start (development):

1. Start SQL Server via Docker Compose:

```bash
docker-compose up -d sqlserver
```

2. Update connection string in `src/RecruitmentPortal.API/appsettings.json` if needed.

3. Run the API:

```bash
cd src/RecruitmentPortal.API
dotnet restore
dotnet run
```

4. Frontend (skeleton):

```bash
cd src/frontend
npm install
npm start
```

Default seeded users will be added via migrations/seeders (to implement). See projects for structure.
dbdcecfcbcff353052063cdbaeceone Repository for Projects Code backup
