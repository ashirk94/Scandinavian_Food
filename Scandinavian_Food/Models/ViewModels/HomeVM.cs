using Scandinavian_Food.Models.DomainModels;

namespace Scandinavian_Food.Models.ViewModels
{
    public class HomeVM
    {
        public List<ForumPost> LatestPosts { get; set; } = new();
        public int PostCount { get; set; }
        public int QuestionCount { get; set; }
    }
}
