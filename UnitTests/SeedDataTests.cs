using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.DomainModels;
using Xunit;

namespace UnitTests
{
    /// <summary>Runs the real startup seeding against an in-memory SQLite database.</summary>
    public sealed class SeedDataTests : IDisposable
    {
        private readonly SqliteConnection connection = new SqliteConnection("Data Source=:memory:");

        public SeedDataTests() => connection.Open();

        public void Dispose() => connection.Dispose();

        private ServiceProvider BuildServices()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<SiteDbContext>(o => o.UseSqlite(connection));
            services.AddIdentityCore<AppUser>(IdentitySetup.ConfigurePasswordRules)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<SiteDbContext>();
            return services.BuildServiceProvider();
        }

        private static IConfiguration Config(params (string Key, string Value)[] values) =>
            new ConfigurationBuilder()
                .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string>(v.Key, v.Value)))
                .Build();

        private static async Task RunSeedAsync(ServiceProvider provider, IConfiguration config, DemoOptions demo)
        {
            using var scope = provider.CreateScope();
            await SeedData.InitializeAsync(scope.ServiceProvider, config, demo);
        }

        [Fact]
        public async Task DemoMode_SeedsDemoUsersAdminAndPosts()
        {
            using var provider = BuildServices();
            await RunSeedAsync(provider, Config(), new DemoOptions { Enabled = true, ResetOnStartup = false });

            using var scope = provider.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var context = scope.ServiceProvider.GetRequiredService<SiteDbContext>();

            var admin = await users.FindByNameAsync(SeedData.DemoAdminUserName);
            Assert.NotNull(admin);
            Assert.True(await users.IsInRoleAsync(admin, SeedData.AdminRole));
            Assert.True(await users.CheckPasswordAsync(admin, SeedData.DemoPassword));

            foreach (var name in SeedData.DemoUserNames)
            {
                var member = await users.FindByNameAsync(name);
                Assert.NotNull(member);
                Assert.False(string.IsNullOrWhiteSpace(member.Bio));
                Assert.NotNull(Scandinavian_Food.Models.Nordic.NordicCountries.Get(member.FavoriteCountry));
            }

            var posts = await context.ForumPosts.Include(p => p.ForumReplies).Include(p => p.Poster).ToListAsync();
            Assert.Equal(4, posts.Count);
            Assert.All(posts, p => Assert.NotNull(p.Poster));
            Assert.Contains(posts, p => p.ForumReplies.Count > 0);
        }

        [Fact]
        public async Task DemoMode_SeedingTwice_DoesNotDuplicatePosts()
        {
            using var provider = BuildServices();
            var demo = new DemoOptions { Enabled = true, ResetOnStartup = false };
            await RunSeedAsync(provider, Config(), demo);
            await RunSeedAsync(provider, Config(), demo);

            using var scope = provider.CreateScope();
            Assert.Equal(4, await scope.ServiceProvider.GetRequiredService<SiteDbContext>().ForumPosts.CountAsync());
        }

        [Fact]
        public async Task NormalMode_WithoutPassword_CreatesNoAdmin()
        {
            using var provider = BuildServices();
            await RunSeedAsync(provider, Config(), new DemoOptions { Enabled = false });

            using var scope = provider.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            Assert.Empty(users.Users);
            Assert.Empty(scope.ServiceProvider.GetRequiredService<SiteDbContext>().ForumPosts);
        }

        [Fact]
        public async Task NormalMode_WithPassword_CreatesAdminInAdminRole()
        {
            using var provider = BuildServices();
            var config = Config(("Admin:UserName", "owner"), ("Admin:Password", "s3cret"));
            await RunSeedAsync(provider, config, new DemoOptions { Enabled = false });

            using var scope = provider.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var admin = await users.FindByNameAsync("owner");
            Assert.NotNull(admin);
            Assert.True(await users.IsInRoleAsync(admin, SeedData.AdminRole));
            Assert.True(await users.CheckPasswordAsync(admin, "s3cret"));
        }
    }
}
