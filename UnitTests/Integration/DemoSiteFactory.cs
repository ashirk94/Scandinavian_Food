using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Scandinavian_Food.Models;

namespace UnitTests.Integration
{
    /// <summary>
    /// Runs the real app in memory in demo mode, with its own throwaway SQLite file,
    /// so every test starts from the same freshly seeded data.
    /// </summary>
    public sealed class DemoSiteFactory : WebApplicationFactory<Program>
    {
        private readonly string databasePath =
            Path.Combine(Path.GetTempPath(), $"scandinavian-food-test-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("DemoMode:Enabled", "true");
            builder.UseSetting("DemoMode:ResetOnStartup", "true");
            builder.UseSetting("ConnectionStrings:DemoConnection", $"Data Source={databasePath}");
        }

        /// <summary>Runs <paramref name="action"/> against the app's database.</summary>
        public T WithDb<T>(Func<SiteDbContext, T> action)
        {
            using var scope = Services.CreateScope();
            return action(scope.ServiceProvider.GetRequiredService<SiteDbContext>());
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();
            foreach (var file in new[] { databasePath, databasePath + "-wal", databasePath + "-shm" })
            {
                try { File.Delete(file); } catch (IOException) { }
            }
        }
    }
}
