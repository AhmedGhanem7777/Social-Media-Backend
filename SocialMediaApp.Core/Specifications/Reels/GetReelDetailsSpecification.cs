using SocialMediaApp.Core.Entities.Reels;

namespace SocialMediaApp.Core.Specifications.Reels
{
    public class GetReelDetailsSpecification : BaseSpecifications<Reel, int>
    {
        public GetReelDetailsSpecification(int reelId)
                : base(r => r.Id == reelId)
        {
            AddInclude(r => r.User);
            AddInclude(r => r.Likes);
            AddInclude(r => r.Comments);
            AddInclude(r => r.Shares);
            AddInclude(r => r.SavedByUsers);
            AddInclude(r => r.Views);
            AddInclude(r => r.SharedFromReel);
            AddInclude("SharedFromReel.User");
            AddInclude("SharedFromReel.Likes");
            AddInclude("SharedFromReel.Comments");
            AddInclude("SharedFromReel.Shares");
            AddInclude("SharedFromReel.SavedByUsers");
            AddInclude("SharedFromReel.Views");
            AddInclude(r => r.SharedByUser);
        }
    }
}
