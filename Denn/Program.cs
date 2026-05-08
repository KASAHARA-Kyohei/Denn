using Denn.Components;
using Denn.Data;
using Denn.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
    .AddNegotiate();
builder.Services.AddAuthorization();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IActiveDirectoryUserLookup, ActiveDirectoryUserLookup>();
builder.Services.AddTransient<IClaimsTransformation, ActiveDirectoryClaimsTransformation>();

var databaseProvider = builder.Configuration["Database:Provider"]?.Trim() ?? "SqlServer";
var connectionStringName = databaseProvider.ToLowerInvariant() switch
{
    "postgres" or "postgresql" or "npgsql" => "Postgres",
    "sqlserver" or "sql server" or "mssql" => "SqlServer",
    _ => throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.")
};

var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
    ?? throw new InvalidOperationException($"ConnectionStrings:{connectionStringName} is not configured.");

builder.Services.AddDbContextFactory<AppDbContext>(options =>
{
    if (connectionStringName == "Postgres")
    {
        options.UseNpgsql(connectionString);
        return;
    }

    options.UseSqlServer(connectionString);
});
builder.Services.AddSingleton<MarkdownService>();
builder.Services.AddScoped<SlugService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var dbContext = await app.Services
        .GetRequiredService<IDbContextFactory<AppDbContext>>()
        .CreateDbContextAsync();

    await dbContext.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
