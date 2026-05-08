using Denn.Components;
using Denn.Data;
using Denn.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Http.Features;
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
builder.Services.AddSingleton<IArticleImageStorage, ArticleImageStorage>();
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = ArticleImageStorage.MaxBytes;
});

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

app.MapPost(
        "/api/article-images",
        async (HttpRequest request, IArticleImageStorage storage, CancellationToken cancellationToken) =>
        {
            if (!request.HasFormContentType)
                return Results.BadRequest();

            var form = await request.ReadFormAsync(cancellationToken);
            var file = form.Files["file"];
            if (file is null || file.Length == 0)
                return Results.BadRequest();

            if (file.Length > ArticleImageStorage.MaxBytes)
                return Results.BadRequest();

            await using var stream = file.OpenReadStream();
            var url = await storage.SaveUploadedImageAsync(stream, file.ContentType, file.FileName, cancellationToken);
            return url is null ? Results.BadRequest() : Results.Json(new { url });
        })
    .RequireAuthorization()
    .DisableAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
