using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Scandinavian_Food.Models.DomainModels
{
    public class AppUser : IdentityUser
    {
        [NotMapped]
        public ICollection<string> RoleNames { get; set; }

        /// <summary>A short "about me" shown on the member's profile.</summary>
        [StringLength(200)]
        public string Bio { get; set; }

        /// <summary>Country code from <see cref="Scandinavian_Food.Models.Nordic.NordicCountries"/>, or null.</summary>
        [StringLength(2)]
        public string FavoriteCountry { get; set; }

        public DateTime MemberSince { get; set; } = DateTime.UtcNow;
    }
}
