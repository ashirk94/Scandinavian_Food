using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    /// <summary>Admin moderation for forum ratings.</summary>
    [Authorize(Roles = "Admin")]
    public class ForumRatingsController : Controller
    {
        private readonly SiteDbContext context;

        public ForumRatingsController(SiteDbContext context)
        {
            this.context = context;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext ctx)
        {
            ViewBag.Current = "Admin";
            ViewBag.AdminTab = "Ratings";
        }

        private async Task<AdminRow<ForumRating>> LoadRow(int id)
        {
            var rating = await context.ForumRating.Include(r => r.Rater).FirstOrDefaultAsync(r => r.RatingId == id);
            if (rating == null)
            {
                return null;
            }
            var postText = await context.ForumPosts.Where(p => p.ForumPostId == rating.ForumPostId)
                .Select(p => p.Text).FirstOrDefaultAsync();
            return new AdminRow<ForumRating>(rating, postText);
        }

        public async Task<IActionResult> Index()
        {
            var postTexts = await context.ForumPosts.ToDictionaryAsync(p => p.ForumPostId, p => p.Text);
            var ratings = await context.ForumRating.Include(r => r.Rater)
                .OrderByDescending(r => r.RatingId).ToListAsync();
            return View(ratings
                .Select(r => new AdminRow<ForumRating>(r, postTexts.GetValueOrDefault(r.ForumPostId)))
                .ToList());
        }

        public async Task<IActionResult> Edit(int id)
        {
            var row = await LoadRow(id);
            return row == null ? NotFound() : View(row);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, int rating)
        {
            var row = await LoadRow(id);
            if (row == null)
            {
                return NotFound();
            }
            row.Item.Rating = rating;
            ModelState.Clear();
            if (!TryValidateModel(row.Item))
            {
                return View(row);
            }
            await context.SaveChangesAsync();
            TempData["message"] = "Rating updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var row = await LoadRow(id);
            return row == null ? NotFound() : View(row);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rating = await context.ForumRating.FindAsync(id);
            if (rating != null)
            {
                context.ForumRating.Remove(rating);
                await context.SaveChangesAsync();
                TempData["message"] = "Rating deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
