# MotoVektor Deployment Guide

## Recommended stack

- Application: ASP.NET Core MVC in Docker
- Database: Supabase Postgres
- Hosting: Render, Railway, or Fly.io

## Required environment variables

```text
ConnectionStrings__DefaultConnection=Host=aws-0-<region>.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
```

## Render

1. Create a new Web Service from the repository.
2. Choose `Docker` as the runtime.
3. Add the environment variables listed above.
4. Deploy the service.

## Railway

1. Create a new project from the repository.
2. Let Railway build from the root `Dockerfile`.
3. Add the environment variables listed above.
4. Deploy and bind a public domain.

## Fly.io

1. Install `flyctl` and run `fly launch`.
2. Confirm `internal_port = 8080`.
3. Add secrets with `fly secrets set`.
4. Run `fly deploy`.

## Notes

- For Supabase on public container hosts, prefer the session pooler connection string.
- The application still keeps only two business tables: `Users` and `Orders`.
- The motorcycle catalog remains in the service layer by design to match the coursework limitation.
