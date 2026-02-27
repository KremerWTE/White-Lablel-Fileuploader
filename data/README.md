# Data Directory

This directory contains database seed data, migration scripts, and reference data
for the WTE File Upload Portal (FileUploader-WL).

## Structure

```
data/
├── seeds/        # Seed scripts for initial/reference data
├── migrations/   # Standalone SQL migration scripts (outside EF Core)
└── README.md     # This file
```

## EF Core Migrations

EF Core migration files live in `WTEFileUploader/Migrations/`.
To create a new migration:
```bash
dotnet ef migrations add MigrationName --project WTEFileUploader
```

To apply migrations:
```bash
dotnet ef database update --project WTEFileUploader
```

## Seed Scripts

PowerShell and SQL seed scripts for white-label clients and initial setup:

| Script | Purpose |
|--------|---------|
| `seeds/seed-clients.ps1` | PowerShell fallback seeder for 7 white-label clients |
| `seeds/seed-white-label-clients.sql` | SQL-direct seed for white-label clients |
| `migrations/migrate-max-uploads-per-hour.ps1` | One-time column migration script |

> **Tip:** The application also runs idempotent seeding on startup via
> `WTEFileUploader/Data/ClientDomainSeeder.cs`.
