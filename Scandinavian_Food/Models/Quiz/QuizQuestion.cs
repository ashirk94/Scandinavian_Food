namespace Scandinavian_Food.Models.Quiz
{
    public record QuizOption(string Key, string Text);

    public record QuizQuestion(
        int Id,
        string Prompt,
        IReadOnlyList<QuizOption> Options,
        string CorrectKey,
        string Explanation)
    {
        public QuizOption CorrectOption => Options.First(o => o.Key == CorrectKey);
    }
}
