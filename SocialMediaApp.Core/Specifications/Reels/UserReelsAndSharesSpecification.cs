using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class UserReelsAndSharesSpecification : BaseSpecifications<Reel, int>
    {
        public UserReelsAndSharesSpecification(string userId, int pageIndex, int pageSize)
             : base(p => p.UserId == userId)
        {
            AddInclude(p => p.User);
            AddInclude("SharedFromReel");
            AddInclude("SharedFromReel.User");
            AddInclude("SharedFromReel.Likes");
            AddInclude("SharedFromReel.Comments");
            AddInclude("SharedFromReel.Reposts");
            AddInclude("SharedByUser");

            ApplyOrderByDescending(p => p.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
