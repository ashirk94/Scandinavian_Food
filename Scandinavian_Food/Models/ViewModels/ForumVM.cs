using Scandinavian_Food.Models.DomainModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Scandinavian_Food.Models.ViewModels
{
    public class ForumVM
    {
        public List<ForumPost> Posts { get; set; }

        [StringLength(100, MinimumLength = 3)]
        [Required]
        public string PostText { get; set; }
    }
}
