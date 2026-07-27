using Cher.Components;
using Cher.Components.Services;
using Cher.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// DATABASE
// ----------------------

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json.");

builder.Services.AddDbContextFactory<CherDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 36)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(3)
    ));

// ----------------------
// APPLICATION SERVICES
// ----------------------
// ClosetService owns CRUD + persistence for clothing items and saved outfits.
// OutfitEngine owns the rule-based scoring/generation logic and is fully decoupled
// from EF Core so it can be unit tested with plain in-memory lists.

builder.Services.AddScoped<ClosetService>();
builder.Services.AddSingleton<IOutfitEngine, OutfitEngine>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ----------------------
// BUILD APP
// ----------------------

var app = builder.Build();

// ----------------------
// PIPELINE
// ----------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Apply any pending EF Core migrations automatically on startup in Development,
// so a fresh clone + `dotnet run` "just works" against a local MySQL instance.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<CherDbContext>>();
    await using var db = await dbFactory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
}

app.Run();
