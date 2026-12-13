
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using StockManager.Web.Data;
using StockManager.Web.Models;

var builder = WebApplication.CreateBuilder(args);

// MySQL databaseverbinding
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("De databaseverbinding is niet ingesteld.");

var mysqlSettings = new MySqlConnectionStringBuilder(connectionString);

Console.WriteLine($"Database: {mysqlSettings.Database}");

// Rechtstreekse MySQL-verbinding testen
try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("Rechtstreekse MySQL-verbinding succesvol!");
}
catch (Exception ex)
{
    Console.WriteLine($"MySQL-fout ({ex.GetType().Name}): {ex.Message}");
}

// MySQL-serverversie
var serverVersion = new MySqlServerVersion(new Version(8, 4, 13));

// Databasecontext registreren
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

// ASP.NET Core Identity registreren
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Lockout.AllowedForNewUsers = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Instellingen voor de authenticatiecookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// MVC registreren
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Rollen automatisch aanmaken
await IdentitySeeder.SeedRolesAsync(app.Services);

// Voorbeeldgegevens automatisch toevoegen
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DatabaseSeeder.SeedAsync(dbContext);
}

// HTTP-foutafhandeling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Authenticatie en autorisatie
app.UseAuthentication();
app.UseAuthorization();

// Statische bestanden
app.MapStaticAssets();

// MVC-routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
