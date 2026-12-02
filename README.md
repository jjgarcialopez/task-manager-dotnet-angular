# Task Manager — Full Stack REST API Application

A full-stack CRUD web application built to manage daily tasks, featuring a RESTful API in **.NET / C#**, a relational database in **PostgreSQL**, and a reactive frontend in **Angular**.

## Tech Stack

- **Backend:** C#, ASP.NET Core Web API, Entity Framework Core, Swagger (OpenAPI)
- **Frontend:** Angular, TypeScript, HTML5, CSS3
- **Database:** PostgreSQL
- **Version Control:** Git & GitHub

## Features

- **Create** new tasks with title and optional description (`POST /api/tasks`)
- **Read** all tasks ordered by creation date (`GET /api/tasks`)
- **Update** task details or toggle completion status (`PUT /api/tasks/{id}`)
- **Delete** tasks permanently (`DELETE /api/tasks/{id}`)
- Persistent storage with PostgreSQL and automated schema migrations via EF Core

## Prerequisites

- [.NET SDK 8+](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) & [Angular CLI](https://angular.dev/)
- [PostgreSQL](https://www.postgresql.org/)

## Getting Started

### 1. Clone the repository
```bash
git clone [https://github.com/YOUR_USERNAME/task-manager.git](https://github.com/YOUR_USERNAME/task-manager.git)
cd task-manager