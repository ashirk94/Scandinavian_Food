using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.Repositories;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    public class ForumController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly IPostRepository posts;

        public ForumController(UserManager<AppUser> userManager, IPostRepository posts)
        {
            this.userManager = userManager;
            this.posts = posts;
        }

        private ForumVM BuildForum(string postText = "") => new ForumVM
        {
            Posts = posts.ForumPosts.OrderByDescending(p => p.PostDate).ToList(),
            PostText = postText
        };

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Current = "Forum";
            return View(BuildForum());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Index(ForumVM forumVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Current = "Forum";
                return View(BuildForum(forumVM.PostText));
            }

            var post = new ForumPost
            {
                Text = forumVM.PostText.Trim(),
                Poster = await userManager.GetUserAsync(User)
            };
            await posts.Insert(post);
            await posts.Save();
            TempData["message"] = "Your post is live.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AddReply(int id)
        {
            var post = await posts.GetById(id);
            if (post == null)
            {
                return NotFound();
            }
            ViewBag.Current = "Forum";
            ViewBag.Post = post;
            return View(new ReplyVM { ForumPostId = id });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReply(ReplyVM replyVM)
        {
            var post = await posts.GetById(replyVM.ForumPostId);
            if (post == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Current = "Forum";
                ViewBag.Post = post;
                return View(replyVM);
            }

            post.ForumReplies.Add(new ForumReply
            {
                ReplyText = replyVM.ReplyText.Trim(),
                ForumPostId = post.ForumPostId,
                Replier = await userManager.GetUserAsync(User)
            });
            await posts.Update(post);
            TempData["message"] = "Reply added.";
            return RedirectToAction(nameof(Index), null, $"post-{post.ForumPostId}");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AddRating(int id)
        {
            var post = await posts.GetById(id);
            if (post == null)
            {
                return NotFound();
            }
            var user = await userManager.GetUserAsync(User);
            var existing = post.ForumRatings.FirstOrDefault(r => r.Rater != null && r.Rater.Id == user?.Id);

            ViewBag.Current = "Forum";
            ViewBag.Post = post;
            return View(new RatingVM { ForumPostId = id, Rating = existing?.Rating ?? 0 });
        }

        /// <summary>Each user has one rating per post; rating again updates it.</summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddRating(RatingVM ratingVM)
        {
            var post = await posts.GetById(ratingVM.ForumPostId);
            if (post == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Current = "Forum";
                ViewBag.Post = post;
                return View(ratingVM);
            }

            var user = await userManager.GetUserAsync(User);
            var existing = post.ForumRatings.FirstOrDefault(r => r.Rater != null && r.Rater.Id == user?.Id);
            if (existing != null)
            {
                existing.Rating = ratingVM.Rating;
                TempData["message"] = "Rating updated.";
            }
            else
            {
                post.ForumRatings.Add(new ForumRating
                {
                    ForumPostId = post.ForumPostId,
                    Rating = ratingVM.Rating,
                    Rater = user
                });
                TempData["message"] = "Thanks for rating!";
            }
            await posts.Update(post);
            return RedirectToAction(nameof(Index), null, $"post-{post.ForumPostId}");
        }
    }
}
