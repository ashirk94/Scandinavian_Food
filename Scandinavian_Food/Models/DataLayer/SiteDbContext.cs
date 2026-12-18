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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Deleting a user keeps their posts, replies and ratings and shows them as "(deleted user)".
            builder.Entity<ForumPost>().HasOne(p => p.Poster).WithMany().OnDelete(DeleteBehavior.SetNull);
            builder.Entity<ForumReply>().HasOne(r => r.Replier).WithMany().OnDelete(DeleteBehavior.SetNull);
            builder.Entity<ForumRating>().HasOne(r => r.Rater).WithMany().OnDelete(DeleteBehavior.SetNull);
        }
    }
}
