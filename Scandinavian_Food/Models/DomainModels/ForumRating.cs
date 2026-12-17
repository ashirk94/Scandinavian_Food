using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.DomainModels
{
    public class ForumRating
    {
        [Key]
        public int RatingId { get; set; }
        public int ForumPostId { get; set; }
        public int Rating { get; set; }
        public AppUser Rater { get; set; }
    }
}
