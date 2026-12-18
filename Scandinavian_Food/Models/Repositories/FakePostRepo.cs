using Scandinavian_Food.Models.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Scandinavian_Food.Models.Repositories
{
    public class FakePostRepo : IPostRepository
    {
        List<ForumPost> posts = new List<ForumPost>();

        public IQueryable<ForumPost> ForumPosts
        {
            get { return posts.AsQueryable<ForumPost>(); }
        }

        public Task<ForumPost> GetById(int id)
        {
            return Task.FromResult(posts.FirstOrDefault(p => p.ForumPostId == id));
        }

        public Task Insert(ForumPost post)
        {
            posts.Add(post);
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            posts.RemoveAll(p => p.ForumPostId == id);
            return Task.CompletedTask;
        }

        public Task Update(ForumPost post)
        {
            int index = posts.FindIndex(p => p.ForumPostId == post.ForumPostId);
            if (index >= 0)
            {
                posts[index] = post;
            }
            return Task.CompletedTask;
        }

        public Task Save()
        {
            return Task.CompletedTask;
        }
    }
}
