# DW Dynamics 365 — Custom Dual Write Mapper

Custom Dual Write solution for mapping entities between D365 Finance & Operations and Dataverse.

## Features

- **Entity Browser** — Browse entities from both D365 F&O and Dataverse environments
- **Field Explorer** — View all fields, types, keys, and constraints for any entity
- **Mapping Editor** — Create field-to-field mappings between F&O and Dataverse entities
- **JSON Storage** — All mappings stored as JSON in Azure Blob Storage

## Architecture

- **Frontend**: Blazor WebAssembly (.NET 8)
- **Backend**: Azure Functions (.NET 8, Isolated Worker)
- **Hosting**: Azure Static Web Apps (Standard)
- **Storage**: Azure Blob Storage

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Developer CLI (azd)](https://aka.ms/azd-install)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-tools)
- App Registration in Azure AD with access to D365 F&O and Dataverse

## Local Development

1. Configure `src/Api/local.settings.json` with your environment URLs and credentials
2. Start the API:
   ```bash
   cd src/Api
   func start
   ```
3. Start the Client (in another terminal):
   ```bash
   cd src/Client
   dotnet run
   ```

## Deploy to Azure

```bash
azd auth login
azd init
azd up
```

After deployment, configure the app settings in the Static Web App for your D365/Dataverse credentials.

## Configuration

| Setting | Description |
|---------|-------------|
| `FnO__BaseUrl` | D365 F&O URL (e.g., `https://yourenv.operations.dynamics.com`) |
| `FnO__TenantId` | Azure AD Tenant ID |
| `FnO__ClientId` | App Registration Client ID for F&O |
| `FnO__ClientSecret` | App Registration Client Secret for F&O |
| `Dataverse__BaseUrl` | Dataverse URL (e.g., `https://yourorg.crm.dynamics.com`) |
| `Dataverse__TenantId` | Azure AD Tenant ID |
| `Dataverse__ClientId` | App Registration Client ID |
| `Dataverse__ClientSecret` | App Registration Client Secret |
| `Storage__ConnectionString` | Azure Blob Storage connection string |
| `Storage__ContainerName` | Container name (default: `mappings`) |
