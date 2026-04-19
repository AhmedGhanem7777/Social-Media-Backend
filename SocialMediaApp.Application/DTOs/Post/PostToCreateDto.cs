using Microsoft.AspNetCore.Http;

namespace SocialMediaApp.Application.DTOs.Post
{
    public class PostToCreateDto
    {
        public string? Content { get; set; }
        public IFormFile? ContentUrl { get; set; }
    }
}
