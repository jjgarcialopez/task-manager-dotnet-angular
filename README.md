# Task Manager

A full-stack task management application with an Angular frontend, an ASP.NET Core REST API, and PostgreSQL persistence.

## Screenshot

Preview of the interface with sample tasks:

![Task Manager interface with sample tasks](docs/images/task-manager.png)

## Features

- Create, list, update, complete, and delete tasks.
- Persist tasks in PostgreSQL using Entity Framework Core migrations.
- Explore the API with Swagger while the backend is running.

## Tech stack

- **Backend:** C#, ASP.NET Core 8, Entity Framework Core
- **Frontend:** Angular, TypeScript
- **Database:** PostgreSQL

## Run locally

### Prerequisites

- .NET 8 SDK
- Node.js and npm
- PostgreSQL

### Backend

Create a PostgreSQL database named `taskmanager_db`, then configure the connection string with .NET User Secrets:

```powershell
cd backend
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=taskmanager_db;Username=YOUR_USER;Password=YOUR_PASSWORD"
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef database update
dotnet run --urls http://localhost:5298
```

### Frontend

In another terminal, from the repository root:

```powershell
cd frontend
npm install
npm start
```

Open `http://localhost:4200`. The frontend calls the API at `http://localhost:5298`.

## GitHub About

Suggested description: **A full-stack task manager built with ASP.NET Core, Angular, and PostgreSQL.**

Suggested topics: `csharp`, `dotnet`, `angular`, `typescript`, `postgresql`, `rest-api`, `fullstack`.