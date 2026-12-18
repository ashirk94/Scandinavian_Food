using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    /// <summary>Admin moderation for forum replies.</summary>
    [Authorize(Roles = "Admin")]
    public class ForumRepliesController : Controller
    {
        private readonly SiteDbContext context;

        public ForumRepliesController(SiteDbContext context)
        {
            this.context = context;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext ctx)
        {
            ViewBag.Current = "Admin";
            ViewBag.AdminTab = "Replies";
        }

        private async Task<AdminRow<ForumReply>> LoadRow(int id)
        {
            var reply = await context.ForumReply.Include(r => r.Replier).FirstOrDefaultAsync(r => r.ReplyId == id);
            if (reply == null)
            {
                return null;
            }
            var postText = await context.ForumPosts.Where(p => p.ForumPostId == reply.ForumPostId)
                .Select(p => p.Text).FirstOrDefaultAsync();
            return new AdminRow<ForumReply>(reply, postText);
        }

        public async Task<IActionResult> Index()
        {
            var postTexts = await context.ForumPosts.ToDictionaryAsync(p => p.ForumPostId, p => p.Text);
            var replies = await context.ForumReply.Include(r => r.Replier)
                .OrderByDescending(r => r.ReplyDate).ToListAsync();
            return View(replies
                .Select(r => new AdminRow<ForumReply>(r, postTexts.GetValueOrDefault(r.ForumPostId)))
                .ToList());
        }

        public async Task<IActionResult> Edit(int id)
        {
            var row = await LoadRow(id);
            return row == null ? NotFound() : View(row);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string replyText)
        {
            var row = await LoadRow(id);
            if (row == null)
            {
                return NotFound();
            }
            row.Item.ReplyText = replyText?.Trim();
            ModelState.Clear();
            if (!TryValidateModel(row.Item))
            {
                return View(row);
            }
            await context.SaveChangesAsync();
            TempData["message"] = "Reply updated.";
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
            var reply = await context.ForumReply.FindAsync(id);
            if (reply != null)
            {
                context.ForumReply.Remove(reply);
                await context.SaveChangesAsync();
                TempData["message"] = "Reply deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
