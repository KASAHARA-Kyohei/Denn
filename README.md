# IntraZenn

IntraZenn is an internal Zenn-like knowledge sharing app built with Blazor Web App, Interactive Server rendering, SQL Server, Entity Framework Core Code First, and Markdig.

## Requirements

- .NET 8 SDK
- SQL Server 2022
- Visual Studio 2022 or .NET CLI

In this workspace, `dotnet` may not be on `PATH`. If that happens, use `C:\Program Files\dotnet\dotnet.exe`.

## Connection String

Update `YOUR_PASSWORD` in [Denn/appsettings.json](Denn/appsettings.json) to the actual password for the SQL Server login `intrazenn_user`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=IntraZenn;User Id=intrazenn_user;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

Create the SQL Server login and permissions for your local environment before running `database update`. Do not create application tables by hand; use EF Core migrations.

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

## Routes

- `/` article list and title/body search
- `/articles/new` create article
- `/articles/{id:int}` article details, Markdown display, delete
- `/articles/{id:int}/edit` edit article
- `/tags/{name}` tag article list
