using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Models.Quiz;
using Scandinavian_Food.Models.ViewModels;

namespace Scandinavian_Food.Controllers
{
    public class QuizController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Current = "Quiz";
            return View(new QuizVM());
        }

        [HttpPost]
        public IActionResult Index(QuizVM quiz)
        {
            ViewBag.Current = "Quiz";
            quiz.Answers ??= new();

            var unanswered = QuizGrader.Unanswered(quiz.Questions, quiz.Answers);
            if (unanswered.Count > 0)
            {
                ModelState.AddModelError("",
                    $"Please answer every question ({unanswered.Count} left).");
                return View(quiz);
            }

            quiz.Result = QuizGrader.Grade(quiz.Questions, quiz.Answers);
            return View(quiz);
        }
    }
}
