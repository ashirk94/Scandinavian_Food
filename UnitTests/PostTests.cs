using Microsoft.AspNetCore.Mvc;
using Scandinavian_Food.Controllers;
using Scandinavian_Food.Models.DomainModels;
using Scandinavian_Food.Models.Repositories;
using Scandinavian_Food.Models.ViewModels;
using Xunit;

namespace UnitTests
{
    public class PostTests
    {
        [Fact]
        public async Task Index_ReturnsAllPostsNewestFirst()
        {
            var fakePostRepo = new FakePostRepo();
            var controller = new ForumController(null, fakePostRepo);

            var newer = new ForumPost { Text = "world", ForumPostId = 2, PostDate = new DateTime(2022, 1, 2) };
            var older = new ForumPost { Text = "hello", ForumPostId = 1, PostDate = new DateTime(2022, 1, 1) };
            await fakePostRepo.Insert(newer);
            await fakePostRepo.Insert(older);

            var viewResult = Assert.IsType<ViewResult>(controller.Index());
            var model = Assert.IsType<ForumVM>(viewResult.Model);

            Assert.Equal(2, model.Posts.Count);
            Assert.Equal("world", model.Posts[0].Text);
            Assert.Equal("hello", model.Posts[1].Text);
            Assert.Equal("", model.PostText);
        }

        [Fact]
        public void AverageRating_IsNullWithoutRatings_AndAveragesOtherwise()
        {
            var post = new ForumPost { Text = "lefse" };
            Assert.Null(post.AverageRating);

            post.ForumRatings.Add(new ForumRating { Rating = 9 });
            post.ForumRatings.Add(new ForumRating { Rating = 6 });
            Assert.Equal(7.5, post.AverageRating);
        }

        [Fact]
        public async Task FakeRepo_Update_ReplacesThePost()
        {
            var repo = new FakePostRepo();
            await repo.Insert(new ForumPost { Text = "before", ForumPostId = 5 });

            await repo.Update(new ForumPost { Text = "after", ForumPostId = 5 });

            Assert.Equal("after", (await repo.GetById(5)).Text);
            Assert.Single(repo.ForumPosts);
        }

        [Fact]
        public async Task FakeRepo_Delete_RemovesOnlyThatPost()
        {
            var repo = new FakePostRepo();
            await repo.Insert(new ForumPost { Text = "keep", ForumPostId = 1 });
            await repo.Insert(new ForumPost { Text = "remove", ForumPostId = 2 });

            await repo.Delete(2);

            Assert.Equal(new[] { "keep" }, repo.ForumPosts.Select(p => p.Text));
        }

        [Fact]
        public async Task FakeRepo_GetById_FindsPostById()
        {
            var repo = new FakePostRepo();
            await repo.Insert(new ForumPost { Text = "first", ForumPostId = 10 });
            await repo.Insert(new ForumPost { Text = "second", ForumPostId = 20 });

            Assert.Equal("second", (await repo.GetById(20)).Text);
            Assert.Null(await repo.GetById(0));
        }
    }
}
