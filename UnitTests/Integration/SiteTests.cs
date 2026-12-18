using System.Net;
using Microsoft.EntityFrameworkCore;
using Scandinavian_Food.Models.DataLayer;
using Scandinavian_Food.Models.Quiz;
using Xunit;

namespace UnitTests.Integration
{
    /// <summary>
    /// End-to-end tests over HTTP against the real app (routing, views, Identity,
    /// anti-forgery and the database). Each test gets a freshly seeded demo database.
    /// </summary>
    public sealed class SiteTests : IDisposable
    {
        private readonly DemoSiteFactory factory = new();
        private readonly BrowserSession browser;

        public SiteTests()
        {
            browser = new BrowserSession(factory);
        }

        public void Dispose() => factory.Dispose();

        private const string Member = "Ingrid";

        public static TheoryData<string> AdminPages => new()
        {
            "/Admin", "/Admin/Add", "/ForumPosts", "/ForumPosts/Create", "/ForumPosts/Edit/1",
            "/ForumReplies", "/ForumRatings"
        };

        // ---------- Public pages ----------

        [Theory]
        [InlineData("/")]
        [InlineData("/Forum")]
        [InlineData("/Quiz")]
        [InlineData("/about")]
        [InlineData("/history")]
        [InlineData("/Account/LogIn")]
        [InlineData("/Account/Register")]
        public async Task PublicPages_LoadForAnonymousVisitors(string url)
        {
            var response = await browser.Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HomePage_ShowsSeededPostsAndAllFiveCountries()
        {
            var html = await browser.GetHtml("/");

            Assert.Contains("Kanelbullar recipe swap?", html);
            foreach (var country in new[] { "Norway", "Sweden", "Denmark", "Finland", "Iceland" })
            {
                Assert.Contains(country, html);
            }
        }

        [Fact]
        public async Task HistoryPage_IsInTheNavAndCoversEveryEra()
        {
            var home = await browser.GetHtml("/");
            var history = await browser.GetHtml("/history");

            Assert.Contains("href=\"/history\"", home);
            foreach (var era in Scandinavian_Food.Models.Nordic.FoodHistory.Eras)
            {
                Assert.Contains(System.Net.WebUtility.HtmlEncode(era.Title), history);
            }
        }

        [Fact]
        public async Task OldHistoryAddress_RedirectsPermanentlyToAbout()
        {
            var response = await browser.Client.GetAsync("/Home/History");

            Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
            Assert.Equal("/about", response.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task DarkReader_IsOnlyLockedOutInTheSitesOwnDarkMode()
        {
            var html = await browser.GetHtml("/");

            // No lock in the page itself, so Dark Reader can darken the light theme...
            Assert.DoesNotContain("<meta name=\"darkreader-lock\"", html);
            // ...and the early theme script adds the lock only when the site is showing its dark theme.
            Assert.Contains("lock.name = \"darkreader-lock\"", html);
            Assert.Contains("<meta name=\"color-scheme\" content=\"light dark\"", html);
        }

        [Fact]
        public async Task UnknownPost_Returns404()
        {
            await browser.LogIn(Member);

            var response = await browser.Client.GetAsync("/Forum/AddReply/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ---------- Authentication and authorization ----------

        [Fact]
        public async Task LogIn_WithDemoAccount_SignsIn()
        {
            var response = await browser.LogIn(Member);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("Log out", await browser.GetHtml("/"));
        }

        [Fact]
        public async Task LogIn_WithWrongPassword_ShowsError()
        {
            var response = await browser.LogIn(Member, "wrong-password1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("username and password don&#x27;t match", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Register_CreatesAccountAndSignsIn()
        {
            var response = await browser.Submit("/Account/Register", "/Account/Register",
                ("Username", "Freja"), ("Password", "lingon1"), ("ConfirmPassword", "lingon1"));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains("Freja", await browser.GetHtml("/"));
        }

        [Fact]
        public async Task Register_WithMismatchedPasswords_ShowsError()
        {
            var response = await browser.Submit("/Account/Register", "/Account/Register",
                ("Username", "Freja"), ("Password", "lingon1"), ("ConfirmPassword", "lingon2"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("The passwords don&#x27;t match.", await response.Content.ReadAsStringAsync());
            Assert.Equal(0, factory.WithDb(db => db.Users.Count(u => u.UserName == "Freja")));
        }

        [Theory]
        [MemberData(nameof(AdminPages))]
        public async Task AdminPages_RedirectAnonymousVisitorsToLogIn(string url)
        {
            var response = await browser.Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/LogIn", response.Headers.Location?.PathAndQuery, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [MemberData(nameof(AdminPages))]
        public async Task AdminPages_DenyRegularMembers(string url)
        {
            await browser.LogIn(Member);

            var response = await browser.Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/AccessDenied", response.Headers.Location?.PathAndQuery);
        }

        [Theory]
        [MemberData(nameof(AdminPages))]
        public async Task AdminPages_OpenForAdmins(string url)
        {
            await browser.LogIn(SeedData.DemoAdminUserName);

            var response = await browser.Client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ---------- Security ----------

        [Fact]
        public async Task Post_WithoutAntiforgeryToken_IsRejected()
        {
            await browser.LogIn(Member);

            var response = await browser.Client.PostAsync("/Forum",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["PostText"] = "No token here" }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(0, factory.WithDb(db => db.ForumPosts.Count(p => p.Text == "No token here")));
        }

        [Fact]
        public async Task AnonymousPost_IsSentToLogIn()
        {
            var response = await browser.Submit("/Account/LogIn", "/Forum", ("PostText", "Sneaky post"));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.StartsWith("/Account/LogIn", response.Headers.Location?.PathAndQuery, StringComparison.OrdinalIgnoreCase);
        }

        // ---------- Forum ----------

        [Fact]
        public async Task Member_CanPost_AndItAppearsFirst()
        {
            await browser.LogIn(Member);

            var response = await browser.Submit("/Forum", "/Forum", ("PostText", "Fårikål season is here!"));

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            var html = await browser.GetHtml("/Forum");
            Assert.True(html.IndexOf("Fårikål season is here!", StringComparison.Ordinal) <
                        html.IndexOf("Kanelbullar recipe swap?", StringComparison.Ordinal));
            Assert.Equal(Member, factory.WithDb(db =>
                db.ForumPosts.Include(p => p.Poster).Single(p => p.Text == "Fårikål season is here!").Poster.UserName));
        }

        [Fact]
        public async Task TooShortPost_ShowsErrorAndIsNotSaved()
        {
            await browser.LogIn(Member);
            int before = factory.WithDb(db => db.ForumPosts.Count());

            var response = await browser.Submit("/Forum", "/Forum", ("PostText", "Hi"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Posts must be 3 to 100 characters.", await response.Content.ReadAsStringAsync());
            Assert.Equal(before, factory.WithDb(db => db.ForumPosts.Count()));
        }

        [Fact]
        public async Task Member_CanReply()
        {
            await browser.LogIn(Member);
            int postId = factory.WithDb(db => db.ForumPosts.Single(p => p.Text.StartsWith("Kanelbullar")).ForumPostId);

            await browser.Submit($"/Forum/AddReply/{postId}", "/Forum/AddReply",
                ("ForumPostId", postId.ToString()), ("ReplyText", "More butter and a shorter bake."));

            Assert.Equal(1, factory.WithDb(db => db.ForumReply.Count(r => r.ForumPostId == postId)));
        }

        [Fact]
        public async Task RatingTwice_KeepsOneRatingPerMember()
        {
            await browser.LogIn(Member);
            int postId = factory.WithDb(db => db.ForumPosts.Single(p => p.Text.StartsWith("Kanelbullar")).ForumPostId);

            await browser.Submit($"/Forum/AddRating/{postId}", "/Forum/AddRating", ("ForumPostId", postId.ToString()), ("Rating", "3"));
            await browser.Submit($"/Forum/AddRating/{postId}", "/Forum/AddRating", ("ForumPostId", postId.ToString()), ("Rating", "8"));

            var ratings = factory.WithDb(db => db.ForumRating.Include(r => r.Rater)
                .Where(r => r.ForumPostId == postId && r.Rater.UserName == Member).Select(r => r.Rating).ToList());
            Assert.Equal(new[] { 8 }, ratings);
        }

        [Fact]
        public async Task RatingOutOfRange_IsRejected()
        {
            await browser.LogIn(Member);
            int postId = factory.WithDb(db => db.ForumPosts.Single(p => p.Text.StartsWith("Kanelbullar")).ForumPostId);

            var response = await browser.Submit($"/Forum/AddRating/{postId}", "/Forum/AddRating",
                ("ForumPostId", postId.ToString()), ("Rating", "11"));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(0, factory.WithDb(db => db.ForumRating.Count(r => r.ForumPostId == postId)));
        }

        // ---------- Quiz ----------

        [Fact]
        public async Task Quiz_SubmittedThroughTheForm_IsGraded()
        {
            var answers = QuizBank.Questions.Select(q => ($"Answers[{q.Id}]", q.CorrectKey)).ToArray();

            var response = await browser.Submit("/Quiz", "/Quiz", answers);

            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains($"{QuizBank.Questions.Count}/{QuizBank.Questions.Count}", html);
            Assert.Contains("Perfect score", html);
        }

        // ---------- Moderation ----------

        [Fact]
        public async Task Admin_DeletingUser_KeepsTheirPosts()
        {
            await browser.LogIn(SeedData.DemoAdminUserName);
            int svensPosts = factory.WithDb(db => db.ForumPosts.Count(p => p.Poster.UserName == "Sven"));

            var response = await browser.Submit("/Admin", "/Admin/Delete/demo-sven");

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(0, factory.WithDb(db => db.Users.Count(u => u.UserName == "Sven")));
            Assert.Equal(svensPosts, factory.WithDb(db => db.ForumPosts.Count(p => p.Poster == null)));
            Assert.Contains("(deleted user)", await browser.GetHtml("/Forum"));
        }

        [Fact]
        public async Task Admin_CannotDeleteOwnAccount()
        {
            await browser.LogIn(SeedData.DemoAdminUserName);

            await browser.Submit("/Admin", $"/Admin/Delete/demo-{SeedData.DemoAdminUserName}");

            Assert.Equal(1, factory.WithDb(db => db.Users.Count(u => u.UserName == SeedData.DemoAdminUserName)));
        }

        [Fact]
        public async Task Admin_EditingPost_KeepsAuthorAndDate()
        {
            await browser.LogIn(SeedData.DemoAdminUserName);
            var original = factory.WithDb(db => db.ForumPosts.Include(p => p.Poster).Single(p => p.Text.StartsWith("Lefse")));

            await browser.Submit($"/ForumPosts/Edit/{original.ForumPostId}", $"/ForumPosts/Edit/{original.ForumPostId}",
                ("Text", "Lefse is best with butter and sugar. (edited)"));

            var edited = factory.WithDb(db => db.ForumPosts.Include(p => p.Poster).Single(p => p.ForumPostId == original.ForumPostId));
            Assert.Equal("Lefse is best with butter and sugar. (edited)", edited.Text);
            Assert.Equal(original.Poster.UserName, edited.Poster.UserName);
            Assert.Equal(original.PostDate, edited.PostDate);
        }

        [Fact]
        public async Task Admin_DeletingPost_AlsoDeletesRepliesAndRatings()
        {
            await browser.LogIn(SeedData.DemoAdminUserName);
            int postId = factory.WithDb(db => db.ForumPosts.Single(p => p.Text.StartsWith("Lefse")).ForumPostId);

            await browser.Submit($"/ForumPosts/Delete/{postId}", $"/ForumPosts/Delete/{postId}");

            Assert.Equal(0, factory.WithDb(db => db.ForumPosts.Count(p => p.ForumPostId == postId)));
            Assert.Equal(0, factory.WithDb(db => db.ForumReply.Count(r => r.ForumPostId == postId)));
            Assert.Equal(0, factory.WithDb(db => db.ForumRating.Count(r => r.ForumPostId == postId)));
        }

        // ---------- Database ----------

        [Fact]
        public void Database_MatchesTheModel()
        {
            // Fails if someone changes the model without adding a migration.
            Assert.False(factory.WithDb(db => db.Database.HasPendingModelChanges()));
            Assert.Empty(factory.WithDb(db => db.Database.GetPendingMigrations()));
        }
    }
}
