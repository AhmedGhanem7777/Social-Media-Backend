using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class ReelsWithSpecificuserSpecification : BaseSpecifications<Reel, int>
    {
        public ReelsWithSpecificuserSpecification(string userId, int pageIndex, int pageSize)
            :base(p => p.UserId == userId)
        {
            AddInclude(p => p.User);
            ApplyOrderByDescending(p => p.CreatedAt);
            ApplyPagination((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
