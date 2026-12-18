using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scandinavian_Food.Models.DomainModels;

namespace Scandinavian_Food.Models.DataLayer
{
    public static class SeedData
    {
        public const string AdminRole = "Admin";

        // Demo accounts. These passwords are public on purpose: they only exist in the demo database.
        public const string DemoAdminUserName = "demoadmin";
        public const string DemoPassword = "demo123";
        // Two Norwegian and two Swedish members.
        public static readonly string[] DemoUserNames = { "Ingrid", "Lars", "Astrid", "Sven" };

        // Profile details for the demo accounts: favourite country, bio and join date.
        private static readonly Dictionary<string, (string Country, string Bio, DateTime Since)> DemoProfiles = new()
        {
            [DemoAdminUserName] = (Nordic.NordicCountries.Norway,
                "Keeps the forum tidy. Has eaten more lefse than is probably wise.", new DateTime(2021, 10, 3, 0, 0, 0, DateTimeKind.Utc)),
            ["Ingrid"] = (Nordic.NordicCountries.Norway,
                "Bergen born and raised. Lefse purist and proud defender of brunost.", new DateTime(2022, 2, 14, 0, 0, 0, DateTimeKind.Utc)),
            ["Lars"] = (Nordic.NordicCountries.Norway,
                "From Trondheim. Makes fårikål every September, whether anyone asks or not.", new DateTime(2023, 9, 24, 0, 0, 0, DateTimeKind.Utc)),
            ["Astrid"] = (Nordic.NordicCountries.Sweden,
                "Stockholm home cook. Cures her own gravlax and has strong opinions about dill.", new DateTime(2024, 6, 21, 0, 0, 0, DateTimeKind.Utc)),
            ["Sven"] = (Nordic.NordicCountries.Sweden,
                "Malmö. Still chasing the perfect kanelbulle, one dry batch at a time.", new DateTime(2025, 10, 4, 0, 0, 0, DateTimeKind.Utc))
        };

        /// <summary>
        /// Creates or migrates the database, then seeds either the demo data (demo mode)
        /// or the real admin account (when an admin password is configured).
        /// </summary>
        public static async Task InitializeAsync(IServiceProvider services, IConfiguration config, DemoOptions demo)
        {
            var context = services.GetRequiredService<SiteDbContext>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(SeedData));

            if (demo.Enabled && demo.ResetOnStartup)
            {
                await context.Database.EnsureDeletedAsync();
            }
            await context.Database.MigrateAsync();

            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            await EnsureRoleAsync(roleManager, AdminRole);

            if (demo.Enabled)
            {
                await SeedDemoDataAsync(context, userManager, logger);
                return;
            }

            var adminUserName = config["Admin:UserName"];
            if (string.IsNullOrWhiteSpace(adminUserName))
            {
                adminUserName = "admin";
            }
            var adminPassword = config["Admin:Password"];
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning(
                    "No admin password configured, so no admin account was created. " +
                    "Set one with: dotnet user-secrets set \"Admin:Password\" \"<password>\" " +
                    "(or the Admin__Password environment variable).");
                return;
            }
            await EnsureUserAsync(userManager, adminUserName, adminPassword, logger, AdminRole);
        }

        public static async Task SeedDemoDataAsync(SiteDbContext context, UserManager<AppUser> userManager, ILogger logger)
        {
            var admin = await EnsureUserAsync(userManager, DemoAdminUserName, DemoPassword, logger, AdminRole, DemoUserId(DemoAdminUserName));
            await ApplyDemoProfileAsync(userManager, admin);

            var users = new List<AppUser>();
            foreach (var name in DemoUserNames)
            {
                var user = await EnsureUserAsync(userManager, name, DemoPassword, logger, id: DemoUserId(name));
                await ApplyDemoProfileAsync(userManager, user);
                users.Add(user);
            }

            if (await context.ForumPosts.AnyAsync())
            {
                return;
            }

            var now = DateTime.UtcNow;
            var (ingrid, lars, astrid, sven) = (users[0], users[1], users[2], users[3]);
            var posts = new List<ForumPost>
            {
                new ForumPost
                {
                    Text = "Lefse is best with butter and sugar. Fight me.",
                    Poster = ingrid,
                    PostDate = now.AddDays(-6),
                    ForumReplies =
                    {
                        new ForumReply { ReplyText = "Cinnamon sugar is the only correct answer.", Replier = sven, ReplyDate = now.AddDays(-5) },
                        new ForumReply { ReplyText = "Lingonberry jam, every time.", Replier = astrid, ReplyDate = now.AddDays(-4) }
                    },
                    ForumRatings =
                    {
                        new ForumRating { Rating = 9, Rater = sven },
                        new ForumRating { Rating = 7, Rater = astrid }
                    }
                },
                new ForumPost
                {
                    Text = "Has anyone tried making gravlax at home? How long do you cure it?",
                    Poster = astrid,
                    PostDate = now.AddDays(-4),
                    ForumReplies =
                    {
                        new ForumReply { ReplyText = "Two to three days in the fridge, weighted down.", Replier = lars, ReplyDate = now.AddDays(-3) }
                    },
                    ForumRatings =
                    {
                        new ForumRating { Rating = 8, Rater = ingrid }
                    }
                },
                new ForumPost
                {
                    Text = "Brunost on waffles: genius or crime?",
                    Poster = lars,
                    PostDate = now.AddDays(-2),
                    ForumReplies =
                    {
                        new ForumReply { ReplyText = "Genius. Add a spoon of sour cream and some jam.", Replier = ingrid, ReplyDate = now.AddDays(-2).AddHours(3) }
                    },
                    ForumRatings =
                    {
                        new ForumRating { Rating = 9, Rater = astrid },
                        new ForumRating { Rating = 6, Rater = sven }
                    }
                },
                new ForumPost
                {
                    Text = "Kanelbullar recipe swap? Mine always come out too dry.",
                    Poster = sven,
                    PostDate = now.AddDays(-1)
                }
            };

            context.ForumPosts.AddRange(posts);
            await context.SaveChangesAsync();
        }

        private static async Task ApplyDemoProfileAsync(UserManager<AppUser> userManager, AppUser user)
        {
            if (user == null || user.Bio != null || !DemoProfiles.TryGetValue(user.UserName, out var profile))
            {
                return;
            }
            user.FavoriteCountry = profile.Country;
            user.Bio = profile.Bio;
            user.MemberSince = profile.Since;
            await userManager.UpdateAsync(user);
        }

        // Fixed IDs keep a demo login cookie valid after the demo database is reset.
        private static string DemoUserId(string userName) => "demo-" + userName.ToLowerInvariant();

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private static async Task<AppUser> EnsureUserAsync(
            UserManager<AppUser> userManager, string userName, string password, ILogger logger, string role = null, string id = null)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser { UserName = userName };
                if (id != null)
                {
                    user.Id = id;
                }
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    logger.LogError("Could not create user {UserName}: {Errors}", userName,
                        string.Join(" ", result.Errors.Select(e => e.Description)));
                    return null;
                }
            }
            if (role != null && !await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
            return user;
        }
    }
}
