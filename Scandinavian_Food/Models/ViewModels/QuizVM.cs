using Microsoft.AspNetCore.Mvc.ModelBinding;
using Scandinavian_Food.Models.Quiz;

namespace Scandinavian_Food.Models.ViewModels
{
    public class QuizVM
    {
        [BindNever]
        public IReadOnlyList<QuizQuestion> Questions { get; set; } = QuizBank.Questions;

        /// <summary>Selected option key per question id, posted as Answers[questionId].</summary>
        public Dictionary<int, string> Answers { get; set; } = new();

        [BindNever]
        public QuizResult Result { get; set; }
    }
}
