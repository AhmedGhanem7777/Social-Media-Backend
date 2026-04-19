using SocialMediaApp.Core.Entities.Stories;

namespace SocialMediaApp.Core.Specifications.Stories
{
    public class StoriesDetailsSpecification : BaseSpecifications<Story, int>
    {
        public StoriesDetailsSpecification(int storyId)
            : base(s => s.Id == storyId)
        {
            AddInclude(s => s.User);
            AddInclude(s => s.Views);
        }
    }
}
