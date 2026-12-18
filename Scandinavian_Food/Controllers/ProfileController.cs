using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.Nordic;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    /// <summary>Member profiles: a public page per member, and settings for your own account.</summary>
    [Route("profile")]
    public class ProfileController : Controller
    {
        private readonly SiteDbContext context;
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly DemoOptions demo;

        public ProfileController(SiteDbContext context, UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager, DemoOptions demo)
        {
            this.context = context;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.demo = demo;
        }

        /// <summary>/profile goes to your own profile.</summary>
        [Authorize]
        [HttpGet("")]
        public IActionResult Mine() =>
            RedirectToAction(nameof(Show), new { userName = User.Identity!.Name });

        [HttpGet("{userName}")]
        public async Task<IActionResult> Show(string userName)
        {
            var member = await userManager.FindByNameAsync(userName);
            if (member == null)
            {
                return NotFound();
            }

            var posts = await context.ForumPosts
                .Include(p => p.Poster)
                .Include(p => p.ForumReplies).ThenInclude(r => r.Replier)
                .Include(p => p.ForumRatings).ThenInclude(r => r.Rater)
                .Where(p => p.Poster.Id == member.Id)
                .OrderByDescending(p => p.PostDate)
                .ToListAsync();

            var ratingsReceived = posts.SelectMany(p => p.ForumRatings).Select(r => r.Rating).ToList();

            ViewBag.Current = member.UserName == User.Identity?.Name ? "Profile" : null;
            return View(new ProfileVM
            {
                Member = member,
                IsAdmin = await userManager.IsInRoleAsync(member, SeedData.AdminRole),
                IsOwnProfile = member.Id == userManager.GetUserId(User),
                Posts = posts,
                ReplyCount = await context.ForumReply.CountAsync(r => r.Replier.Id == member.Id),
                RatingsGiven = await context.ForumRating.CountAsync(r => r.Rater.Id == member.Id),
                AverageRatingReceived = ratingsReceived.Count == 0 ? null : ratingsReceived.Average()
            });
        }

        [Authorize]
        [HttpGet("edit")]
        public async Task<IActionResult> Edit()
        {
            var me = await userManager.GetUserAsync(User);
            return View(Settings(me, new EditProfileVM { Bio = me.Bio, FavoriteCountry = me.FavoriteCountry }));
        }

        [Authorize]
        [HttpPost("edit")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Profile")] EditProfileVM input)
        {
            var me = await userManager.GetUserAsync(User);
            if (input.FavoriteCountry != null && NordicCountries.Get(input.FavoriteCountry) == null)
            {
                ModelState.AddModelError("Profile.FavoriteCountry", "Pick one of the listed countries.");
            }
            if (!ModelState.IsValid)
            {
                return View(Settings(me, input));
            }

            me.Bio = string.IsNullOrWhiteSpace(input.Bio) ? null : input.Bio.Trim();
            me.FavoriteCountry = input.FavoriteCountry;
            await userManager.UpdateAsync(me);
            TempData["message"] = "Profile saved.";
            return RedirectToAction(nameof(Show), new { userName = me.UserName });
        }

        [Authorize]
        [HttpPost("password")]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordVM input)
        {
            var me = await userManager.GetUserAsync(User);
            var profile = new EditProfileVM { Bio = me.Bio, FavoriteCountry = me.FavoriteCountry };

            if (IsSharedDemoAccount(me))
            {
                TempData["error"] = "The demo accounts share a public password, so it can't be changed. Sign up for your own account to try this.";
                return RedirectToAction(nameof(Edit));
            }
            if (!ModelState.IsValid)
            {
                return View(nameof(Edit), Settings(me, profile, input));
            }

            var result = await userManager.ChangePasswordAsync(me, input.CurrentPassword, input.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Code == "PasswordMismatch")
                    {
                        ModelState.AddModelError("Password.CurrentPassword", "Your current password is incorrect.");
                    }
                    else
                    {
                        ModelState.AddModelError("Password.NewPassword", error.Description);
                    }
                }
                return View(nameof(Edit), Settings(me, profile, input));
            }

            await signInManager.RefreshSignInAsync(me);
            TempData["message"] = "Password changed.";
            return RedirectToAction(nameof(Edit));
        }

        private bool IsSharedDemoAccount(AppUser user) =>
            demo.Enabled &&
            (user.UserName == SeedData.DemoAdminUserName || SeedData.DemoUserNames.Contains(user.UserName));

        private ProfileSettingsVM Settings(AppUser me, EditProfileVM profile, ChangePasswordVM password = null)
        {
            ViewBag.Current = "Profile";
            return new ProfileSettingsVM
            {
                UserName = me.UserName,
                Profile = profile,
                Password = password ?? new ChangePasswordVM(),
                CanChangePassword = !IsSharedDemoAccount(me)
            };
        }
    }
}
