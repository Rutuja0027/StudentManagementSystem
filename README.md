# Student Management System

A lightweight ASP.NET Core Web API for managing student records with JWT-based authentication, Swagger documentation, and SQL Server persistence.

## Tech Stack

- .NET 10 Web API
- Entity Framework Core
- SQL Server
- JWT authentication with Bearer tokens
- Swagger / OpenAPI


## Project Overview

This repository contains:

- `StudentManagement.API` — the Web API application
- `StudentManagement.Tests` — test project for the solution

## Features

- User login via `POST /api/auth/login`
- CRUD operations for students
- JWT protected endpoints for student management
- Centralized exception handling middleware
- Swagger UI for API exploration in development

## Solution Structure

```text
StudentManagementSystem/
├── StudentManagement.API/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   └── Program.cs
└── StudentManagement.Tests/
```

## Prerequisites

Before running the project, make sure you have:

- .NET 10 SDK
- SQL Server instance available locally or remotely
- Access to a database named `StudentManagementDb` (or update the connection string in `appsettings.json`)

## Configuration

The API uses `appsettings.json` for connection and JWT settings.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "ThisIsASecretKeyForStudentManagementApi2026",
    "Issuer": "StudentManagementAPI",
    "Audience": "StudentManagementClient"
  }
}
```

Update the `DefaultConnection` value to match your SQL Server instance.

## Running the API

From the repository root:

```bash
dotnet restore

dotnet build

dotnet run --project StudentManagement.API
```

The API will run using the configured ASP.NET Core development settings.

## Database Setup

The project includes EF Core migrations under the `Migrations` folder.

To apply the database schema:

```bash
dotnet ef database update --project StudentManagement.API
```

If `dotnet ef` is not available globally, you can use the project-local tools through the API project configuration.

## API Endpoints

### Authentication

#### Login

- Method: `POST`
- Route: `/api/auth/login`
- Request body:

```json
{
  "username": "admin",
  "password": "password"
}
```

Response includes a JWT token when credentials are valid.

### Students

All `/api/students` routes require authentication.

- `GET /api/students` — get all students
- `GET /api/students/{id}` — get a student by ID
- `POST /api/students` — create a student
- `PUT /api/students/{id}` — update a student
- `DELETE /api/students/{id}` — delete a student

### Example Authorization Header

```http
Authorization: Bearer <your-jwt-token>
```

## Swagger

When running in development, Swagger UI is enabled automatically.

Open the following URL in your browser:

```text
http://localhost:<port>/swagger
```

## Running Tests

```bash
dotnet test StudentManagement.Tests
```

## Notes

- The `StudentManagement.API` project uses centralized middleware for exception handling.
- JWT settings must be configured before the API can run successfully.
- The current repository is a good starting point for a student CRUD API and can be extended with role-based authorization, validation, and additional domain logic.
