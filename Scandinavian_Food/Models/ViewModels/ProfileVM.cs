using System.ComponentModel.DataAnnotations;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.Nordic;

namespace Scandinavian_Food.Models.ViewModels
{
    public class ProfileVM
    {
        public AppUser Member { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsOwnProfile { get; set; }
        public List<ForumPost> Posts { get; set; } = new();
        public int ReplyCount { get; set; }
        public int RatingsGiven { get; set; }

        /// <summary>Average of the ratings other members gave this member's posts.</summary>
        public double? AverageRatingReceived { get; set; }

        public Country FavoriteCountry => NordicCountries.Get(Member?.FavoriteCountry);
    }

    public class EditProfileVM
    {
        [StringLength(200, ErrorMessage = "Keep your bio under 200 characters.")]
        [Display(Name = "Bio")]
        public string Bio { get; set; }

        [Display(Name = "Favourite Nordic country")]
        public string FavoriteCountry { get; set; }
    }

    public class ChangePasswordVM
    {
        [Required(ErrorMessage = "Enter your current password.")]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Enter a new password.")]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "The new passwords don't match.")]
        [Display(Name = "Confirm new password")]
        public string ConfirmNewPassword { get; set; }
    }

    /// <summary>The profile edit page: both forms plus whether passwords can be changed.</summary>
    public class ProfileSettingsVM
    {
        public EditProfileVM Profile { get; set; } = new();
        public ChangePasswordVM Password { get; set; } = new();
        public bool CanChangePassword { get; set; } = true;
        public string UserName { get; set; }
    }
}
