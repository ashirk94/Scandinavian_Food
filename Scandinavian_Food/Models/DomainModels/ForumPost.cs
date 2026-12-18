using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.DomainModels
{
    public class ForumPost
    {
        public int ForumPostId { get; set; }

        [StringLength(100, MinimumLength = 3)]
        [Required]
        public string Text { get; set; }

        public DateTime PostDate { get; set; } = DateTime.UtcNow;
        public AppUser Poster { get; set; }
        public List<ForumReply> ForumReplies { get; set; } = new();
        public List<ForumRating> ForumRatings { get; set; } = new();

        /// <summary>Average rating, or null when nobody has rated the post yet.</summary>
        public double? AverageRating => ForumRatings.Count == 0 ? null : ForumRatings.Average(r => r.Rating);
    }
}
