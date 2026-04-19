using Microsoft.AspNetCore.Http;

namespace SocialMediaApp.Application.DTOs.Stories
{
    public class StoryToCreateDto
    {
        public required IFormFile MediaUrl { get; set; }
    }
}
