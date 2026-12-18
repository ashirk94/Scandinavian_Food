using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.ViewModels
{
    public class ReplyVM
    {
        public int ForumPostId { get; set; }

        [StringLength(100, MinimumLength = 3, ErrorMessage = "Replies must be 3 to 100 characters.")]
        [Required(ErrorMessage = "Write a reply first.")]
        [Display(Name = "Your reply")]
        public string ReplyText { get; set; }
    }
}
