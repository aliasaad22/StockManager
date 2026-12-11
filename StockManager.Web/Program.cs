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

var serverVersion = new MySqlServerVersion(new Version(8, 4, 13));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

var app = builder.Build();
await IdentitySeeder.SeedRolesAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
