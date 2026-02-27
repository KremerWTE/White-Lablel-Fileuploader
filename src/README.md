# Source Code

This project uses the standard .NET project layout.

The application source code lives in:

| Directory | Contents |
|-----------|----------|
| `../WTEFileUploader/` | Main ASP.NET Core Razor Pages app |
| `../WTEFileUploader.Tests/` | xUnit test project |

## Project Structure (within WTEFileUploader/)

```
WTEFileUploader/
├── Config/             # BrandingResolver, config helpers
├── Data/               # EF Core DbContext, Models, Seeders
├── EmailTemplates/     # Razor email templates
├── Migrations/         # EF Core migration history
├── Pages/              # Razor Pages (Admin/, Client/, Api/, Shared/)
├── Properties/         # launchSettings.json
├── Services/           # Business logic services
├── Utils/              # Utility helpers
├── wwwroot/            # Static assets (css/, js/, lib/)
├── appsettings.json    # Configuration (DO NOT commit secrets)
└── Program.cs          # App startup and DI registration
```

> **Note:** This `src/` directory follows the standard repo layout convention.
> The actual .NET solution file is `WTEFileUploader.sln` at the project root.
