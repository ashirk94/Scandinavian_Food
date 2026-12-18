using Scandinavian_Food.Models;
using Scandinavian_Food.Models.Nordic;
using Scandinavian_Food.Models.Quiz;
using Xunit;

namespace UnitTests
{
    /// <summary>Checks the site's built-in content: countries, quiz coverage and project history.</summary>
    public class ContentTests
    {
        [Fact]
        public void Countries_HaveUniqueCodesAndDishes()
        {
            Assert.Equal(NordicCountries.All.Count, NordicCountries.All.Select(c => c.Code).Distinct().Count());
            Assert.All(NordicCountries.All, c => Assert.NotEmpty(c.Dishes));
        }

        [Fact]
        public void Scandinavia_IsNorwaySwedenAndDenmark()
        {
            var scandinavian = NordicCountries.All.Where(c => c.IsScandinavian).Select(c => c.Code).OrderBy(c => c);

            Assert.Equal(new[] { "DK", "NO", "SE" }, scandinavian);
        }

        [Fact]
        public void Get_FindsCountriesByCode()
        {
            Assert.Equal("Norway", NordicCountries.Get(NordicCountries.Norway).Name);
            Assert.Null(NordicCountries.Get("XX"));
        }

        [Fact]
        public void Quiz_CoversEveryCountry()
        {
            var covered = QuizBank.Questions.Select(q => q.Country).Distinct();

            Assert.Equal(NordicCountries.All.Select(c => c.Code).OrderBy(c => c), covered.OrderBy(c => c));
        }

        [Fact]
        public void FoodHistory_EveryEraHasFoodsCountriesAndAFact()
        {
            Assert.NotEmpty(FoodHistory.Eras);
            Assert.All(FoodHistory.Eras, era =>
            {
                Assert.True(era.OnTheTable.Count >= 3, $"{era.Title} needs at least three foods");
                Assert.NotEmpty(era.Countries);
                Assert.All(era.Countries, code => Assert.NotNull(NordicCountries.Get(code)));
                Assert.False(string.IsNullOrWhiteSpace(era.DidYouKnow));
            });
        }

        [Fact]
        public void FoodHistory_IncludesEveryNordicCountry()
        {
            var covered = FoodHistory.Eras.SelectMany(e => e.Countries).Distinct().OrderBy(c => c);

            Assert.Equal(NordicCountries.All.Select(c => c.Code).OrderBy(c => c), covered);
        }

        [Fact]
        public void History_ListsAllSevenLabs()
        {
            var labels = ProjectHistory.Eras.SelectMany(e => e.Milestones).Select(m => m.Label).ToList();

            for (int lab = 1; lab <= 7; lab++)
            {
                Assert.Contains($"Lab {lab}", labels);
            }
        }

        [Fact]
        public void History_EveryMilestoneSaysWhatWasBuiltAndLearned()
        {
            Assert.All(ProjectHistory.Eras.SelectMany(e => e.Milestones), m =>
            {
                Assert.NotEmpty(m.Built);
                Assert.NotEmpty(m.Learned);
            });
        }
    }
}
