using Scandinavian_Food.Models.DomainModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.ViewModels
{
    public class ForumVM
    {
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public List<ForumPost> Posts { get; set; } = new();

        [StringLength(100, MinimumLength = 3, ErrorMessage = "Posts must be 3 to 100 characters.")]
        [Required(ErrorMessage = "Write something before posting.")]
        [Display(Name = "Your post")]
        public string PostText { get; set; }
    }
}
