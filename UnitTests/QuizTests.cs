using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Controllers;
using Scandinavian_Food.Models.Quiz;
using Scandinavian_Food.Models.ViewModels;
using Xunit;

namespace UnitTests
{
    public class QuizTests
    {
        private static Dictionary<int, string> CorrectAnswers() =>
            QuizBank.Questions.ToDictionary(q => q.Id, q => q.CorrectKey);

        private static Dictionary<int, string> WrongAnswers() =>
            QuizBank.Questions.ToDictionary(q => q.Id, q => q.Options.First(o => o.Key != q.CorrectKey).Key);

        [Fact]
        public void QuestionBank_IsWellFormed()
        {
            Assert.NotEmpty(QuizBank.Questions);
            Assert.Equal(QuizBank.Questions.Count, QuizBank.Questions.Select(q => q.Id).Distinct().Count());
            Assert.All(QuizBank.Questions, q =>
            {
                Assert.Contains(q.Options, o => o.Key == q.CorrectKey);
                Assert.Equal(q.Options.Count, q.Options.Select(o => o.Key).Distinct().Count());
                Assert.False(string.IsNullOrWhiteSpace(q.Explanation));
                Assert.NotNull(q.CountryInfo); // every question is tagged with a known Nordic country
            });
        }

        [Fact]
        public void Grade_AllCorrect_ScoresFullMarks()
        {
            var result = QuizGrader.Grade(QuizBank.Questions, CorrectAnswers());

            Assert.Equal(QuizBank.Questions.Count, result.Score);
            Assert.Equal(100, result.Percent);
        }

        [Fact]
        public void Grade_AllWrong_ScoresZero()
        {
            var result = QuizGrader.Grade(QuizBank.Questions, WrongAnswers());

            Assert.Equal(0, result.Score);
            Assert.All(result.Results, r => Assert.False(r.IsCorrect));
        }

        [Fact]
        public void Grade_IsRepeatable()
        {
            // The old quiz added to its score every time it was graded.
            var answers = CorrectAnswers();
            var first = QuizGrader.Grade(QuizBank.Questions, answers);
            var second = QuizGrader.Grade(QuizBank.Questions, answers);

            Assert.Equal(first.Score, second.Score);
        }

        [Fact]
        public void Unanswered_FindsMissingAndInvalidAnswers()
        {
            var answers = CorrectAnswers();
            var first = QuizBank.Questions[0];
            var second = QuizBank.Questions[1];
            answers.Remove(first.Id);
            answers[second.Id] = "Z";

            var unanswered = QuizGrader.Unanswered(QuizBank.Questions, answers);

            Assert.Equal(new[] { first.Id, second.Id }, unanswered.Select(q => q.Id));
        }

        [Fact]
        public void Get_ShowsQuizWithoutResult()
        {
            var view = Assert.IsType<ViewResult>(new QuizController().Index());
            var model = Assert.IsType<QuizVM>(view.Model);

            Assert.Null(model.Result);
        }

        [Fact]
        public void Post_WithMissingAnswers_ReturnsErrorAndNoResult()
        {
            var controller = new QuizController();
            var answers = CorrectAnswers();
            answers.Remove(QuizBank.Questions[0].Id);

            var view = Assert.IsType<ViewResult>(controller.Index(new QuizVM { Answers = answers }));

            Assert.False(controller.ModelState.IsValid);
            Assert.Null(Assert.IsType<QuizVM>(view.Model).Result);
        }

        [Fact]
        public void Post_WithAllAnswers_ReturnsResult()
        {
            var view = Assert.IsType<ViewResult>(new QuizController().Index(new QuizVM { Answers = CorrectAnswers() }));
            var model = Assert.IsType<QuizVM>(view.Model);

            Assert.NotNull(model.Result);
            Assert.Equal(model.Result.Total, model.Result.Score);
        }
    }
}
