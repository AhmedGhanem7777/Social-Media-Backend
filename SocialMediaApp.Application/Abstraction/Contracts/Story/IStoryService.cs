using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Stories;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace SocialMediaApp.Application.Abstraction.Contracts.Story
{
    public interface IStoryService
    {
        Task<Result> GetStoryDetailsAsync(int storyId, ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default);
        Task<Result> CreateStoryAsync(ClaimsPrincipal claimsPrincipal, StoryToCreateDto dto, CancellationToken cancellationToken = default);
        Task<Result> GetUsersWithActiveStoriesAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default);
    }
}
