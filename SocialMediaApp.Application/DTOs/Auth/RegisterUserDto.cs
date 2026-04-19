using Microsoft.AspNetCore.Http;

namespace SocialMediaApp.Application.DTOs.Auth
{
    public record RegisterUserDto(string FirstName, string LastName, IFormFile? ProfilePicture, string UserName, string Email, string Password, string ConfirmPassword);
}
