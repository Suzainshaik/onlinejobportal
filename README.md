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

2. Update connection string in `dotnetapp/RecruitmentPortal.API/appsettings.json` if needed.

3. Run the API (will listen on port 8080):

```bash
cd dotnetapp/RecruitmentPortal.API
dotnet restore
dotnet run
```

4. Frontend (skeleton):

npm start   # starts simple static server on port 8081
```bash
cd angularapp/frontend
npm install
npm start
```

Default seeded users will be added via migrations/seeders (to implement). See projects for structure.
Default seeded users will be added via the seeder which runs on startup.

Migrations
1. Install the EF Core tools if you don't have them:

```bash
dotnet tool install --global dotnet-ef
```

2. From the repository root, create the initial migration (Persistence project contains the DbContext):

```bash
cd src/RecruitmentPortal.Persistence
dotnet ef migrations add InitialCreate -s ../RecruitmentPortal.API -o Migrations
```

3. Apply migrations (or let the API apply them on startup):

```bash
dotnet ef database update -s ../RecruitmentPortal.API
```

When running the API, the seeder will call `Database.Migrate()` and then seed default users if needed.
After running docker-compose the API will be available at http://localhost:8080 and the frontend at http://localhost:8081
