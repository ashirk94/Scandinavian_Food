using Scandinavian_Food.Infrastructure;
using Scandinavian_Food.Models.Nordic;
using Xunit;

namespace UnitTests
{
    public class UiTests
    {
        [Fact]
        public void AvatarColor_IsStablePerName()
        {
            Assert.Equal(Ui.AvatarColor("Ingrid"), Ui.AvatarColor("Ingrid"));
            Assert.Matches("^#[0-9a-f]{6}$", Ui.AvatarColor("Ingrid"));
        }

        [Fact]
        public void AvatarColor_IsGreyForDeletedUsers()
        {
            Assert.Equal(Ui.AvatarColor(null), Ui.AvatarColor(""));
        }

        [Theory]
        [InlineData("Ingrid", "I")]
        [InlineData(null, "?")]
        [InlineData("  ", "?")]
        public void Initial_UsesFirstLetterOrQuestionMark(string name, string expected)
        {
            Assert.Equal(expected, Ui.Initial(name));
        }

        [Fact]
        public void DisplayName_ShowsDeletedUserForMissingNames()
        {
            Assert.Equal("Sven", Ui.DisplayName("Sven"));
            Assert.Equal(Ui.DeletedUser, Ui.DisplayName(null));
        }

        [Fact]
        public void IsoUtc_TreatsDatabaseDatesAsUtc()
        {
            // SQLite gives back DateTimeKind.Unspecified; the app stores UTC.
            var fromDatabase = new DateTime(2026, 12, 17, 18, 30, 0, DateTimeKind.Unspecified);

            Assert.Equal("2026-12-17T18:30:00Z", Ui.IsoUtc(fromDatabase));
        }

        [Fact]
        public void Flag_DrawsEveryNordicCountry()
        {
            foreach (var country in NordicCountries.All)
            {
                Assert.StartsWith("<svg class=\"flag\"", Ui.Flag(country.Code).ToString());
            }
        }

        [Fact]
        public void Flag_IsEmptyForUnknownCodes()
        {
            Assert.Equal("", Ui.Flag("XX").ToString());
        }

        [Fact]
        public void Flag_IsHiddenFromScreenReadersUnlessLabelled()
        {
            Assert.Contains("aria-hidden=\"true\"", Ui.Flag("NO").ToString());
            Assert.Contains("aria-label=\"Norway\"", Ui.Flag("NO", "Norway").ToString());
        }
    }
}
