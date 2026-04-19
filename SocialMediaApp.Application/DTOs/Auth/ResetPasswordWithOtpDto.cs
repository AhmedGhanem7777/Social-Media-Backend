namespace SocialMediaApp.Application.DTOs.Auth;
public record ResetPasswordWithOtpDto(string Email, string Otp, string NewPassword);