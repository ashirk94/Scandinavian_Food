using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Demo mode: a throwaway database with sample users, posts and a demo admin.
var demo = builder.Configuration.GetSection(DemoOptions.SectionName).Get<DemoOptions>() ?? new DemoOptions();
builder.Services.AddSingleton(demo);

// SQLite database; relative paths are resolved against the project (content root) folder.
var connectionName = demo.Enabled ? "DemoConnection" : "DefaultConnection";
var connectionString = ResolveSqlitePath(
    builder.Configuration.GetConnectionString(connectionName)
        ?? throw new InvalidOperationException($"Connection string '{connectionName}' is missing from configuration."),
    builder.Environment.ContentRootPath);

builder.Services.AddDbContext<SiteDbContext>(options =>
    options.UseSqlite(connectionString, sqlite => sqlite.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddControllersWithViews(options =>
    // Reject any POST without a valid anti-forgery token (forms add the token automatically).
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddIdentity<AppUser, IdentityRole>(IdentitySetup.ConfigurePasswordRules)
    .AddEntityFrameworkStores<SiteDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Create/upgrade the database and seed the admin (or the demo data).
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider, app.Configuration, demo);
}

app.Run();

static string ResolveSqlitePath(string connectionString, string contentRoot)
{
    var csb = new SqliteConnectionStringBuilder(connectionString);
    if (!string.IsNullOrEmpty(csb.DataSource) && csb.DataSource != ":memory:" && !Path.IsPathRooted(csb.DataSource))
    {
        csb.DataSource = Path.Combine(contentRoot, csb.DataSource);
    }
    var directory = Path.GetDirectoryName(csb.DataSource);
    if (!string.IsNullOrEmpty(directory))
    {
        Directory.CreateDirectory(directory);
    }
    return csb.ToString();
}

// Lets the integration tests start the app with WebApplicationFactory<Program>.
public partial class Program { }
