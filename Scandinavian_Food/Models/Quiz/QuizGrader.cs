namespace Scandinavian_Food.Models.Quiz
{
    public record QuestionResult(QuizQuestion Question, string SelectedKey)
    {
        public bool IsCorrect => SelectedKey == Question.CorrectKey;
        public QuizOption SelectedOption => Question.Options.FirstOrDefault(o => o.Key == SelectedKey);
    }

    public record QuizResult(IReadOnlyList<QuestionResult> Results)
    {
        public int Score => Results.Count(r => r.IsCorrect);
        public int Total => Results.Count;
        public int Percent => Total == 0 ? 0 : (int)Math.Round(100.0 * Score / Total);
    }

    public static class QuizGrader
    {
        /// <summary>Questions that have no valid answer in <paramref name="answers"/>.</summary>
        public static IReadOnlyList<QuizQuestion> Unanswered(
            IReadOnlyList<QuizQuestion> questions, IDictionary<int, string> answers) =>
            questions
                .Where(q => answers == null
                    || !answers.TryGetValue(q.Id, out var key)
                    || q.Options.All(o => o.Key != key))
                .ToList();

        /// <summary>Grades every question; a missing answer counts as wrong.</summary>
        public static QuizResult Grade(IReadOnlyList<QuizQuestion> questions, IDictionary<int, string> answers)
        {
            var results = questions
                .Select(q => new QuestionResult(q,
                    answers != null && answers.TryGetValue(q.Id, out var key) ? key : null))
                .ToList();
            return new QuizResult(results);
        }
    }
}
