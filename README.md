# Smart Dairy

Responsive management dashboard for a dairy business. Built with ASP.NET Core 8, Entity Framework Core, SQL Server, JWT authentication, and a vanilla JavaScript frontend.

## Features

- User registration and login
- Role-based Admin and Operator access
- Farmer master data
- Morning/evening and cow/buffalo milk collection entries
- Automatic milk amount calculation
- Payment records
- Daily and monthly reports
- Farmer ledger API
- Responsive desktop and mobile dashboard

## Run locally

1. Update `appsettings.json` or environment variables for SQL Server and JWT configuration.
2. Restore and run:

   ```bash
   dotnet restore
   dotnet run
   ```

3. Open `http://localhost:10000`.
4. Swagger is available at `http://localhost:10000/swagger`.

## Environment variables

```bash
ConnectionStrings__ConStr="Server=...;Database=DbSmartDairy;User Id=...;Password=...;TrustServerCertificate=True"
Jwt__Key="replace-with-a-long-random-secret"
Jwt__Issuer="SmartDairy"
Jwt__Audience="SmartDairyUsers"
```

## API areas

- `/api/Auth`
- `/api/Farmer`
- `/api/MilkCollection`
- `/api/Payment`
- `/api/Dashboard`
- `/api/Reports`
