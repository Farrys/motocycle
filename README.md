# MotoVektor

MotoVektor is a coursework-ready web application for variant 19: an online motorcycle store.
The project was designed so that one codebase can cover all four practical works:

- Practical work 1: static layout, three pages, responsive CSS, custom logo.
- Practical work 2: dynamic forms, client-side validation, JavaScript interactions, API layer.
- Practical work 3: database model with two tables and persistence of registration data.
- Practical work 4: deployment preparation with Docker and hosting instructions.

## Technology stack

- ASP.NET Core MVC (.NET 8)
- C#
- HTML5, CSS3, JavaScript
- Supabase Postgres + Entity Framework Core
- REST-style JSON endpoints for catalog and finance calculations

## Implemented pages

- Home page
- Product detail page
- Contacts page
- Registration / login forms
- Order page

## Database limitation

The database intentionally contains only two tables to match the assignment:

1. `Users`
2. `Orders`

The motorcycle catalog is stored in the service layer as seeded domain objects, not as a database table.

## Supabase setup

1. Create a new project in Supabase.
2. Open `Project Settings -> Database` and copy the Postgres connection string.
3. Prefer the Supabase session pooler connection string for public deployments on Render, Railway, or Fly.io.
4. Put the value into the environment variable `ConnectionStrings__DefaultConnection`.

Example:

```text
Host=aws-0-<region>.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true
```

For local development you can also keep a non-secret fallback in `appsettings.json`, but production should always use environment variables.

## Local run

Prerequisites:
- .NET 8 SDK

Commands:
```bash
dotnet restore
dotnet run
```

Then open:
```text
https://localhost:5001
```

## Deployment

The project includes:

- `Dockerfile`
- `.dockerignore`

It can be deployed to platforms that support ASP.NET Core containers:

- Render
- Railway
- Fly.io
- Azure App Service
- any VPS with Docker support

### Example Docker flow

```bash
docker build -t motovektor .
docker run -p 8080:8080 motovektor
```

### Recommended hosting targets

- Render: convenient for a standard Docker web service and environment variable management
- Railway: convenient when you want a simple Docker deployment flow with project variables
- Fly.io: convenient when you want a small VM/container close to users and full control over runtime

Vercel is not the primary target for this repository because the application is an ASP.NET Core MVC server app rather than a Vercel-native framework.

## Environment variables

Create a local `.env.local` or set variables in your hosting panel:

```text
ConnectionStrings__DefaultConnection=Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true
ASPNETCORE_ENVIRONMENT=Production
```

## Project structure

```text
Controllers/
Data/
Models/
Services/
Views/
wwwroot/
sql/
preview/
docs/
```
