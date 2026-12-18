using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.DomainModels
{
    public class ForumRating
    {
        [Key]
        public int RatingId { get; set; }
        public int ForumPostId { get; set; }

        [Range(1, 10, ErrorMessage = "Rating must be between 1 and 10.")]
        public int Rating { get; set; }
        public AppUser Rater { get; set; }
    }
}
