using Microsoft.AspNetCore.Http;
using SocialMediaApp.Core.Entities.Identity;

namespace SocialMediaApp.Application.DTOs.User
{
    public class UpdateUserDto
    {
        public string? DisplayName { get; set; }
        public string? Bio { get; set; }

        public IFormFile? ProfilePicture { get; set; }
        public IFormFile? CoverPicture { get; set; }

        public UpdateAddressDto? Address { get; set; }
    }
}
