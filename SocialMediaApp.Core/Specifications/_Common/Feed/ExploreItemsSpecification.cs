using SocialMediaApp.Core.Contracts._Common;
using SocialMediaApp.Core.Entities._Common;

namespace SocialMediaApp.Core.Specifications._Common.Feed
{
    public class ExploreItemsSpecification<TContent, TContentView> : BaseSpecifications<TContent, int>
        where TContent : BaseEntity<int>, IViewableContent<TContentView>
        where TContentView : BaseEntity<int>, IContentView, new()
    {
        public ExploreItemsSpecification(string currentUserId, int top = 5)
            : base()
        {
            ApplyOrderByDescending(p => p.Views.Count);
            ApplyPagination(0, top);
        }
    }
}
