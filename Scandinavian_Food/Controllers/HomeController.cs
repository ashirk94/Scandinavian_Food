using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Models;
using Scandinavian_Food.Models.Quiz;
using Scandinavian_Food.Models.Repositories;
using Scandinavian_Food.Models.ViewModels;
using System.Diagnostics;

namespace Scandinavian_Food.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPostRepository posts;

        public HomeController(IPostRepository posts)
        {
            this.posts = posts;
        }

        public IActionResult Index()
        {
            ViewBag.Current = "Home";
            var model = new HomeVM
            {
                LatestPosts = posts.ForumPosts.OrderByDescending(p => p.PostDate).Take(3).ToList(),
                PostCount = posts.ForumPosts.Count(),
                QuestionCount = QuizBank.Questions.Count
            };
            return View(model);
        }

        /// <summary>A short history of Scandinavian and Nordic food.</summary>
        [HttpGet("history")]
        public IActionResult FoodHistory()
        {
            ViewBag.Current = "History";
            return View(Models.Nordic.FoodHistory.Eras);
        }

        /// <summary>How this project grew from a 2021 class lab into the current app.</summary>
        [HttpGet("about")]
        public IActionResult About()
        {
            ViewBag.Current = "About";
            return View(ProjectHistory.Eras);
        }

        /// <summary>The page's old address; keeps existing links working.</summary>
        [HttpGet]
        public IActionResult History() => RedirectToActionPermanent(nameof(About));

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorVM { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
