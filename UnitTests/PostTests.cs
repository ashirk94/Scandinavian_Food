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
        public async Task Index_ReturnsAllPostsOldestFirst()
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
            Assert.Equal("hello", model.Posts[0].Text);
            Assert.Equal("world", model.Posts[1].Text);
            Assert.Equal("", model.PostText);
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
