# CodeFirstEFCore - Entity Framework Core Code-First Example

A .NET 10 console application demonstrating Entity Framework Core (EF Core) with a **Code-First** approach, including:
- 4 entities: `Author`, `Book`, `Category`, `Publisher`
- Foreign key relationships
- Database seeding with sample data
- SQL Server support
- Docker containerization

## Project Structure

```
CodeFirstEFcore/
├── Models/
│   ├── Author.cs
│   ├── Book.cs
│   ├── Category.cs
│   └── Publisher.cs
├── Data/
│   ├── AppDbContext.cs
│   └── Seeder.cs
├── Migrations/
│   └── [Migration files]
├── Program.cs
├── appsettings.json
├── Dockerfile
└── CodeFirstEFCore.csproj
```

## Prerequisites

- .NET 10 SDK
- SQL Server (local, LocalDB, or remote instance)
- Docker (for containerization)

## Running Locally

### 1. Restore dependencies
```powershell
dotnet restore
```

### 2. Update database (apply migrations)
```powershell
dotnet ef database update
```

### 3. Run the application
```powershell
dotnet run
```

**Expected output:**
```
Books in database: 2
```

### Configuration

The connection string is configured in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CodeFirstEfCoreDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**Override via environment variable:**
```powershell
$Env:ConnectionStrings__DefaultConnection = "Server=your-server;Database=your-db;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
dotnet run
```

## Creating Migrations

After modifying entity classes, create a new migration:
```powershell
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

Example:
```powershell
dotnet ef migrations add AddIsbn
dotnet ef database update
```

## Docker Setup

### Build Docker Image
```powershell
docker build -t codefirst-efcore:latest .
```

### Run with SQL Server Container

**1. Start SQL Server container:**
```powershell
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourPassword123!" -p 1433:1433 -d mcr.microsoft.com/mssql/server:latest
```

**2. Run the app container:**
```powershell
docker run `
  -e "ConnectionStrings__DefaultConnection=Server=host.docker.internal;Database=CodeFirstEfCoreDb;User Id=sa;Password=YourPassword123!;MultipleActiveResultSets=true;TrustServerCertificate=True" `
  codefirst-efcore:latest
```

### Using Docker Compose (Alternative)

Create `docker-compose.yml`:
```yaml
version: '3.8'
services:
  mssql:
    image: mcr.microsoft.com/mssql/server:latest
    environment:
      ACCEPT_EULA: Y
      MSSQL_SA_PASSWORD: "YourPassword123!"
    ports:
      - "1433:1433"

  app:
    build: .
    depends_on:
      - mssql
    environment:
      ConnectionStrings__DefaultConnection: "Server=mssql;Database=CodeFirstEfCoreDb;User Id=sa;Password=YourPassword123!;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Run with:
```powershell
docker-compose up
```

## Entity Models

### Author
- `Id` (PK)
- `Name`
- `Books` (Navigation)

### Category
- `Id` (PK)
- `Name`
- `Books` (Navigation)

### Publisher
- `Id` (PK)
- `Name`
- `Books` (Navigation)

### Book
- `Id` (PK)
- `Title`
- `AuthorId` (FK)
- `CategoryId` (FK)
- `PublisherId` (FK)

## Seeding Data

Data seeding is handled by the `Seeder` class in `Data/Seeder.cs`. On application startup:
1. Migrations are applied (`db.Database.Migrate()`)
2. The `Seeder` checks if books already exist
3. If empty, inserts sample data:
   - 2 Authors: Jane Austen, George Orwell
   - 2 Categories: Classic, Dystopia
   - 2 Publishers: Penguin Classics, Secker & Warburg
   - 2 Books: Pride and Prejudice, 1984

## Best Practices Applied

✅ **Dependency Injection**: Services configured in `Program.cs` via `IHost`  
✅ **Configuration Management**: Settings via `appsettings.json` and environment variables  
✅ **Migrations**: Code-first migrations for schema versioning  
✅ **Separation of Concerns**: Seeding logic in dedicated `Seeder` class  
✅ **Connection Fallback**: Supports development (LocalDB) and production (SQL Server)  
✅ **Docker Support**: Multi-stage build for optimized images  

## Troubleshooting

### "Invalid object name 'Books'"
- Run `dotnet ef database update` to apply migrations

### "Connection string not initialized"
- Ensure `appsettings.json` exists in the working directory
- Or set `ConnectionStrings__DefaultConnection` environment variable

### "SSL certificate error" (when using remote SQL Server)
- Add `TrustServerCertificate=True` to connection string (development only)

## License

Open source - feel free to use and modify.
