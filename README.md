# WorkerSample

A minimal .NET 8 worker/console sample demonstrating:

- Generic Host with configuration (JSON, per-environment, user-secrets, env vars)
- Console logging with timestamp formatter
- Optional Windows Event Log provider (creates source once with admin rights)
- Dependency Injection with a simple email service
- A background worker that sends one test email then exits

## Prerequisites

- .NET SDK 8.x
- (Optional) Windows for Event Log tests

## Configure

1. **Set environment (Development recommended at first):**

   **PowerShell**
   ```powershell
   $env:DOTNET_ENVIRONMENT = "Development"
   ```

   **Bash**
   ```bash
   export DOTNET_ENVIRONMENT=Development
   ```

2. **Set SMTP settings in `appsettings.json` and keep the password out of source control:**

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "AppSettings:Smtp:Password" "your-dev-password"
   ```

3. **(Optional) Windows Event Log source (first run as Administrator):**

   The app will create the source configured in `Logging:EventLog:SourceName` if it doesn't exist.

## Run

```bash
dotnet build
dotnet run --project ./src/WorkerSample/WorkerSample.csproj
```

Check the console output for the log lines and whether the test email was sent.

## Notes

- `DOTNET_ENVIRONMENT` controls which `appsettings.{Environment}.json` file is loaded.
- `appsettings.Development.json` overrides dev-only settings.
- The SMTP password should be stored in user-secrets for Development or environment variables / Key Vault in deployed environments.
