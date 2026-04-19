using Microsoft.AspNetCore.Http;

namespace SocialMediaApp.Application.DTOs.Reels
{
    public class ReelToCreateDto
    {
        public required IFormFile VideoUrl { get; set; }
        public string? Caption { get; set; }
    }
}
