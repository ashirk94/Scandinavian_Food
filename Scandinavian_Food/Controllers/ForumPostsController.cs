using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DomainModels;

namespace Scandinavian_Food.Controllers
{
    /// <summary>Admin moderation for forum posts.</summary>
    [Authorize(Roles = "Admin")]
    public class ForumPostsController : Controller
    {
        private readonly SiteDbContext context;
        private readonly UserManager<AppUser> userManager;

        public ForumPostsController(SiteDbContext context, UserManager<AppUser> userManager)
        {
            this.context = context;
            this.userManager = userManager;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext ctx)
        {
            ViewBag.Current = "Admin";
            ViewBag.AdminTab = "Posts";
        }

        public async Task<IActionResult> Index()
        {
            var posts = await context.ForumPosts
                .Include(p => p.Poster)
                .Include(p => p.ForumReplies)
                .Include(p => p.ForumRatings)
                .OrderByDescending(p => p.PostDate)
                .ToListAsync();
            return View(posts);
        }

        public IActionResult Create() => View(new ForumPost());

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Text")] ForumPost forumPost)
        {
            if (!ModelState.IsValid)
            {
                return View(forumPost);
            }
            forumPost.Poster = await userManager.GetUserAsync(User);
            forumPost.PostDate = DateTime.UtcNow;
            context.Add(forumPost);
            await context.SaveChangesAsync();
            TempData["message"] = "Post created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await context.ForumPosts.Include(p => p.Poster).FirstOrDefaultAsync(p => p.ForumPostId == id);
            return post == null ? NotFound() : View(post);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Text")] ForumPost input)
        {
            var post = await context.ForumPosts.Include(p => p.Poster).FirstOrDefaultAsync(p => p.ForumPostId == id);
            if (post == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                post.Text = input.Text;
                return View(post);
            }
            // Only the text changes; the author and date are kept.
            post.Text = input.Text.Trim();
            await context.SaveChangesAsync();
            TempData["message"] = "Post updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var post = await context.ForumPosts
                .Include(p => p.Poster)
                .Include(p => p.ForumReplies)
                .Include(p => p.ForumRatings)
                .FirstOrDefaultAsync(p => p.ForumPostId == id);
            return post == null ? NotFound() : View(post);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await context.ForumPosts.FindAsync(id);
            if (post != null)
            {
                context.ForumPosts.Remove(post); // replies and ratings are deleted with it
                await context.SaveChangesAsync();
                TempData["message"] = "Post deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
