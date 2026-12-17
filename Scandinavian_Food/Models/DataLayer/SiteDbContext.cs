using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.DomainModels;

namespace Scandinavian_Food.Models
{
    public class SiteDbContext : IdentityDbContext<AppUser>
    {
        public SiteDbContext() { }
        public SiteDbContext(DbContextOptions<SiteDbContext> options) : base(options)
        { }
        public DbSet<ForumPost> ForumPosts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //seeds users and posts
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();
        }

        public DbSet<Scandinavian_Food.Models.DomainModels.ForumReply> ForumReply { get; set; }

        public DbSet<Scandinavian_Food.Models.DomainModels.ForumRating> ForumRating { get; set; }
    }
}
