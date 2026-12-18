namespace Scandinavian_Food.Models.Quiz
{
    public record QuizOption(string Key, string Text);

    public record QuizQuestion(
        int Id,
        string Prompt,
        IReadOnlyList<QuizOption> Options,
        string CorrectKey,
        string Explanation,
        string Country = null)
    {
        public QuizOption CorrectOption => Options.First(o => o.Key == CorrectKey);

        /// <summary>The country the dish belongs to, from <see cref="Nordic.NordicCountries"/>.</summary>
        public Nordic.Country CountryInfo => Nordic.NordicCountries.Get(Country);
    }
}
