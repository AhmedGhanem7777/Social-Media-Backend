namespace SocialMediaApp.Application.DTOs.Auth
{
    public record RevokeTokenDto(string Token, string RefreshToken);
}
