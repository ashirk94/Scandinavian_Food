using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models.DomainModels;

namespace Scandinavian_Food.Models
{
    public class SiteDbContext : IdentityDbContext<AppUser>
    {
        public SiteDbContext(DbContextOptions<SiteDbContext> options) : base(options)
        { }

        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<ForumReply> ForumReply { get; set; }
        public DbSet<ForumRating> ForumRating { get; set; }
    }
}
