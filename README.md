# TravelERP (ASP.NET Core MVC + ADO.NET + SQL Server)

## 1) SQL Server database schema
- `database/01_schema.sql`
- `database/02_stored_procedures.sql`

## 2) Folder structure
```
TravelERP.Web/
  Controllers/
  Data/Repositories/
  Infrastructure/
  Models/
  Services/
  ViewModels/
  Views/
    Dashboard/
    Invoice/
    Lead/
    Quotation/
    Shared/
  Program.cs
  appsettings.json
database/
  01_schema.sql
  02_stored_procedures.sql
```

## Hosting notes (IIS)
1. Publish self-contained/framework-dependent build.
2. Configure IIS site + application pool (No Managed Code).
3. Set connection string in environment-specific `appsettings.*.json` or IIS environment variables.
4. Apply SQL schema and stored procedures before first run.

## Security notes
- Internal modules use RBAC permission checks via `PermissionAttribute`.
- Public quote/invoice pages use GUID token routes.
- Numeric IDs are never exposed in public links.
