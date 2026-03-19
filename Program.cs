using ContractorFinder.Components;
using ContractorFinder.Data;
using ContractorFinder.Models;
using ContractorFinder.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=contractors.db"));

builder.Services.AddScoped<ContractorService>();
builder.Services.AddScoped<UserPreferencesService>();
builder.Services.AddScoped<Localizer>();

builder.Services.AddHttpClient<GeocodingService>(client =>
{
    client.BaseAddress = new Uri("https://api.zippopotam.us/");
});

builder.Services.AddHttpClient<YelpService>(client =>
{
    client.BaseAddress = new Uri("https://api.yelp.com/v3/");
});

// Identity
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Use a fresh isolated connection to check if Identity tables exist
    bool needsRecreate = false;
    if (System.IO.File.Exists("contractors.db"))
    {
        using var probe = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=contractors.db");
        probe.Open();
        using var cmd = probe.CreateCommand();
        cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='AspNetUsers'";
        var tableExists = cmd.ExecuteScalar() != null;

        needsRecreate = !tableExists;
        if (tableExists)
        {
            // Also check if new columns exist
            cmd.CommandText = "PRAGMA table_info(AspNetUsers)";
            using var reader = cmd.ExecuteReader();
            bool hasLanguage = false;
            while (reader.Read())
                if (reader.GetString(1) == "Language") { hasLanguage = true; break; }
            if (!hasLanguage) needsRecreate = true;
        }

        // Add Yelp columns to Contractors if missing (no data wipe needed)
        if (!needsRecreate)
        {
            cmd.CommandText = "PRAGMA table_info(Contractors)";
            using var cr = cmd.ExecuteReader();
            bool hasYelpId = false;
            while (cr.Read())
                if (cr.GetString(1) == "YelpBusinessId") { hasYelpId = true; break; }

            if (!hasYelpId)
            {
                var migrations = new[]
                {
                    "ALTER TABLE Contractors ADD COLUMN \"YelpBusinessId\" TEXT",
                    "ALTER TABLE Contractors ADD COLUMN \"YelpRating\" REAL NOT NULL DEFAULT 0.0",
                    "ALTER TABLE Contractors ADD COLUMN \"YelpReviewCount\" INTEGER NOT NULL DEFAULT 0",
                    "ALTER TABLE Contractors ADD COLUMN \"YelpUrl\" TEXT NOT NULL DEFAULT ''"
                };
                foreach (var sql in migrations)
                {
                    using var a = probe.CreateCommand();
                    a.CommandText = sql;
                    a.ExecuteNonQuery();
                }
            }
        }
    }

    if (needsRecreate)
        db.Database.EnsureDeleted();

    // Add new tables without wiping existing data
    db.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS ""ContractorReviews"" (
            ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_ContractorReviews"" PRIMARY KEY AUTOINCREMENT,
            ""ContractorId"" INTEGER NOT NULL,
            ""UserId"" TEXT NOT NULL,
            ""Rating"" INTEGER NOT NULL,
            ""Comment"" TEXT NOT NULL,
            ""CreatedAt"" TEXT NOT NULL
        )");

    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Auth endpoints (must run in HTTP context, not Blazor SignalR)
app.MapPost("/account/login", async (
    SignInManager<ApplicationUser> signInManager,
    [Microsoft.AspNetCore.Mvc.FromForm] string email,
    [Microsoft.AspNetCore.Mvc.FromForm] string password) =>
{
    var result = await signInManager.PasswordSignInAsync(email, password, isPersistent: true, lockoutOnFailure: false);
    return result.Succeeded
        ? Results.LocalRedirect("/")
        : Results.LocalRedirect("/login?error=1");
});

app.MapPost("/account/register", async (
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    [Microsoft.AspNetCore.Mvc.FromForm] string displayName,
    [Microsoft.AspNetCore.Mvc.FromForm] string email,
    [Microsoft.AspNetCore.Mvc.FromForm] string password,
    [Microsoft.AspNetCore.Mvc.FromForm] string confirmPassword) =>
{
    if (password != confirmPassword)
        return Results.LocalRedirect("/register?error=" + Uri.EscapeDataString("Passwords do not match."));

    var user = new ApplicationUser { UserName = email, Email = email, DisplayName = displayName };
    var result = await userManager.CreateAsync(user, password);
    if (result.Succeeded)
    {
        await signInManager.SignInAsync(user, isPersistent: false);
        return Results.LocalRedirect("/");
    }
    var msg = string.Join(" ", result.Errors.Select(e => e.Description));
    return Results.LocalRedirect("/register?error=" + Uri.EscapeDataString(msg));
});

app.MapPost("/account/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.LocalRedirect("/");
});

app.MapPost("/account/preferences", async (
    HttpContext httpContext,
    UserManager<ApplicationUser> userManager,
    [Microsoft.AspNetCore.Mvc.FromForm] string theme,
    [Microsoft.AspNetCore.Mvc.FromForm] string language) =>
{
    var user = await userManager.GetUserAsync(httpContext.User);
    if (user == null) return Results.LocalRedirect("/login");
    user.Theme = theme;
    user.Language = language;
    await userManager.UpdateAsync(user);
    return Results.LocalRedirect("/profile?saved=1");
}).RequireAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
