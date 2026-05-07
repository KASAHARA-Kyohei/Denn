# IntraZenn

IntraZenn is an internal Zenn-like knowledge sharing app built with Blazor Web App, Interactive Server rendering, SQL Server or PostgreSQL, Entity Framework Core Code First, and Markdig.

## Requirements

- .NET 8 SDK
- SQL Server 2022 or PostgreSQL
- Visual Studio 2022 or .NET CLI

In this workspace, `dotnet` may not be on `PATH`. If that happens, use `C:\Program Files\dotnet\dotnet.exe`.

## Database Switch

Set `Database:Provider` in [Denn/appsettings.json](Denn/appsettings.json) to `SqlServer` or `Postgres`, then fill the matching connection string in the same file.

```json
{
  "Database": {
    "Provider": "SqlServer"
  },
  "ConnectionStrings": {
    "SqlServer": "Server=localhost;Database=IntraZenn;User Id=intrazenn_user;Password=YOUR_PASSWORD;TrustServerCertificate=True;",
    "Postgres": "Host=localhost;Port=5432;Database=IntraZenn;Username=intrazenn_user;Password=YOUR_PASSWORD"
  }
}
```

The shared EF Core migrations work with both providers. Switch the provider, point it at the corresponding database, then run `dotnet ef database update`.

## Connection String

Update `YOUR_PASSWORD` in the connection string for the provider you are using. For SQL Server, create the login and permissions for `intrazenn_user`; for PostgreSQL, create the role and database before running `database update`. Do not create application tables by hand; use EF Core migrations.

## Setup

```powershell
cd C:\Users\user\source\repos\Denn
dotnet restore .\Denn\Denn.csproj
dotnet ef migrations add InitialCreate --project .\Denn\Denn.csproj --startup-project .\Denn\Denn.csproj
dotnet ef database update --project .\Denn\Denn.csproj --startup-project .\Denn\Denn.csproj
dotnet run --project .\Denn\Denn.csproj
```

If `dotnet` is not on `PATH`, use:

```powershell
& 'C:\Program Files\dotnet\dotnet.exe' restore .\Denn\Denn.csproj
$env:PATH = 'C:\Program Files\dotnet;' + $env:PATH
& 'C:\Users\user\.dotnet\tools\dotnet-ef.exe' database update --project .\Denn\Denn.csproj --startup-project .\Denn\Denn.csproj
& 'C:\Program Files\dotnet\dotnet.exe' run --project .\Denn\Denn.csproj
```

Open `http://localhost:5206` or `https://localhost:7216` after the app starts.

## Windows Integrated Authentication (Intranet)

For AD/Windows integrated authentication in development, start with the `IIS Express` profile in Visual Studio. This project enables Windows authentication in `Denn/Properties/launchSettings.json` for IIS Express.

If you run with `dotnet run` (`http`/`https` profiles), integrated authentication behavior can differ from IIS Express and usually requires extra host configuration.

## Routes

- `/` article list and title/body search
- `/articles/new` create article
- `/articles/{id:int}` article details, Markdown display, delete
- `/articles/{id:int}/edit` edit article
- `/tags/{name}` tag article list
