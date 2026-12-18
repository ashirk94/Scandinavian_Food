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

        public IActionResult History()
        {
            ViewBag.Current = "History";
            return View(ProjectHistory.Eras);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorVM { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
