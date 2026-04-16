# Dataverse Table Row Scanner

Small .NET console utility that connects to Dataverse and lists every table that contains at least one row.

## Prerequisites

- .NET 8 SDK
- Access to the target Dataverse environment
- A valid Dataverse connection string

## Connection string

Set an environment variable named `DATAVERSE_CONNECTION_STRING`:

```powershell
$env:DATAVERSE_CONNECTION_STRING = "AuthType=ClientSecret;Url=https://yourorg.crm.dynamics.com;ClientId=<app-id>;ClientSecret=<secret>;"
```

Or pass the full connection string as the first argument:

```powershell
dotnet run --project Util/DataverseTableRowScanner/DataverseTableRowScanner.csproj -- "AuthType=ClientSecret;Url=https://yourorg.crm.dynamics.com;ClientId=<app-id>;ClientSecret=<secret>;"
```

## Run

```powershell
dotnet run --project Util/DataverseTableRowScanner/DataverseTableRowScanner.csproj
```

The app prints:

- Total number of tables discovered
- Progress while scanning
- List of tables containing at least one row
- Count of skipped tables when permissions do not allow querying them
