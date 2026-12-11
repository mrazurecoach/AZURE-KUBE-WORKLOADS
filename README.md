# Raju Cloud Training Institute

An ASP.NET Core MVC training institute website with:
- Home page and course catalogue
- Student enrollment form (name, email, phone, city, qualification, course and training mode)
- Contact form
- SQLite database persistence using Entity Framework Core
- Dockerfile with multi-stage .NET 10 build

## Run locally

Install the .NET 10 SDK, then from this folder:

```powershell
dotnet restore
dotnet run
```

Open the URL printed in the terminal.

## Build and run with Docker

```powershell
docker build -t raju-training-institute:v1 .
docker run -d --name raju-training-institute -p 8080:8080 -v institute-data:/app/data raju-training-institute:v1
```

Open: http://localhost:8080

The named Docker volume keeps the SQLite database when the container is replaced.

## Useful Docker commands

```powershell
docker ps
docker logs raju-training-institute
docker stop raju-training-institute
docker rm raju-training-institute
```

## Main project structure

```text
RajuTrainingInstitute/
├── Controllers/
├── Data/
├── Models/
├── Views/
├── wwwroot/css/
├── Dockerfile
├── .dockerignore
├── Program.cs
└── RajuTrainingInstitute.csproj
```

Note: This is a starter training/demo project. Before production use, add authentication and an admin dashboard, protect personal data, configure HTTPS, backups, and operational monitoring.
