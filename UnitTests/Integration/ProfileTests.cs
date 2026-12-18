using System.Net;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.Nordic;
using Xunit;

namespace UnitTests.Integration
{
    /// <summary>End-to-end tests for member profiles and account settings.</summary>
    public sealed class ProfileTests : IDisposable
    {
        private readonly DemoSiteFactory factory = new();
        private readonly BrowserSession browser;

        public ProfileTests()
        {
            browser = new BrowserSession(factory);
        }

        public void Dispose() => factory.Dispose();

        private async Task RegisterFreja(string password = "lingon1") =>
            await browser.Submit("/Account/Register", "/Account/Register",
                ("Username", "Freja"), ("Password", password), ("ConfirmPassword", password));

        [Fact]
        public async Task Profile_ShowsBioCountryAndPosts()
        {
            var html = await browser.GetHtml("/profile/Ingrid");

            Assert.Contains("Lefse purist", html);
            Assert.Contains("Norway", html);
            Assert.Contains("Lefse is best with butter and sugar.", html);
            Assert.DoesNotContain("Kanelbullar recipe swap?", html); // that one is Sven's
        }

        [Fact]
        public async Task Profile_ForUnknownMember_Returns404()
        {
            var response = await browser.Client.GetAsync("/profile/nobody-here");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task ForumAuthorNames_LinkToProfiles()
        {
            var html = await browser.GetHtml("/Forum");

            Assert.Contains("href=\"/profile/Ingrid\"", html);
            Assert.Contains("href=\"/profile/Sven\"", html);
        }

        [Fact]
        public async Task MyProfile_RedirectsToYourOwnPage()
        {
            await browser.LogIn("Lars");

            var response = await browser.Client.GetAsync("/profile");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/profile/Lars", response.Headers.Location?.OriginalString);
        }

        [Theory]
        [InlineData("/profile")]
        [InlineData("/profile/edit")]
        public async Task ProfileSettings_RequireLogIn(string url)
        {
            var response = await browser.Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/LogIn", response.Headers.Location?.PathAndQuery, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task EditProfile_SavesBioAndCountry()
        {
            await browser.LogIn("Astrid");

            var response = await browser.Submit("/profile/edit", "/profile/edit",
                ("Profile.Bio", "Now cooking my way through Danish smørrebrød."), ("Profile.FavoriteCountry", NordicCountries.Denmark));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var astrid = factory.WithDb(db => db.Users.Single(u => u.UserName == "Astrid"));
            Assert.Equal("Now cooking my way through Danish smørrebrød.", astrid.Bio);
            Assert.Equal(NordicCountries.Denmark, astrid.FavoriteCountry);
            Assert.Contains("Denmark", await browser.GetHtml("/profile/Astrid"));
        }

        [Fact]
        public async Task EditProfile_RejectsUnknownCountry()
        {
            await browser.LogIn("Astrid");

            var response = await browser.Submit("/profile/edit", "/profile/edit",
                ("Profile.Bio", "Hej"), ("Profile.FavoriteCountry", "XX"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(NordicCountries.Sweden, factory.WithDb(db => db.Users.Single(u => u.UserName == "Astrid").FavoriteCountry));
        }

        [Fact]
        public async Task EditProfile_RejectsTooLongBio()
        {
            await browser.LogIn("Astrid");

            var response = await browser.Submit("/profile/edit", "/profile/edit",
                ("Profile.Bio", new string('a', 201)), ("Profile.FavoriteCountry", NordicCountries.Sweden));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Keep your bio under 200 characters.", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task DemoAccounts_CannotChangeTheSharedPassword()
        {
            await browser.LogIn("Ingrid");

            await browser.Submit("/profile/edit", "/profile/password",
                ("Password.CurrentPassword", SeedData.DemoPassword), ("Password.NewPassword", "takeover9"),
                ("Password.ConfirmNewPassword", "takeover9"));

            // The shared password still works for everyone else.
            var other = new BrowserSession(factory);
            Assert.Equal(HttpStatusCode.Redirect, (await other.LogIn("Ingrid")).StatusCode);
        }

        [Fact]
        public async Task OwnAccount_CanChangePassword()
        {
            await RegisterFreja();

            var response = await browser.Submit("/profile/edit", "/profile/password",
                ("Password.CurrentPassword", "lingon1"), ("Password.NewPassword", "cloudberry2"),
                ("Password.ConfirmNewPassword", "cloudberry2"));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var fresh = new BrowserSession(factory);
            Assert.Equal(HttpStatusCode.OK, (await fresh.LogIn("Freja", "lingon1")).StatusCode); // old one fails
            Assert.Equal(HttpStatusCode.Redirect, (await fresh.LogIn("Freja", "cloudberry2")).StatusCode);
        }

        [Fact]
        public async Task ChangePassword_WithWrongCurrentPassword_ShowsError()
        {
            await RegisterFreja();

            var response = await browser.Submit("/profile/edit", "/profile/password",
                ("Password.CurrentPassword", "wrong1"), ("Password.NewPassword", "cloudberry2"),
                ("Password.ConfirmNewPassword", "cloudberry2"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Your current password is incorrect.", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task NewMembers_GetAJoinDate()
        {
            await RegisterFreja();

            var joined = factory.WithDb(db => db.Users.Single(u => u.UserName == "Freja").MemberSince);
            Assert.True(DateTime.UtcNow - joined < TimeSpan.FromMinutes(5));
        }
    }
}
