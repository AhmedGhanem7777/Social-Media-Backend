using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Auth;
using System.Security.Claims;

namespace SocialMediaApp.Application.Abstraction.Contracts.AuthServices
{
    public interface IAuthService
    {
        Task<Result<UserDto>> LoginUserAsync(LoginUserDto dto, CancellationToken cancellationToken = default);
        Task<Result<string>> RegisterUserAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
        Task<Result<UserDto>> RefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default);
        Task<Result> RevokeTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default);
        Task<Result> ChangePasswordAsync(ClaimsPrincipal userPrincipal, ChangePasswordDto changePasswordDto, CancellationToken cancellationToken = default);
        Task<Result> ConfirmEmailAsync(string token, CancellationToken cancellationToken = default);
        Task<Result> SendResetPasswordOtpAsync(string email, CancellationToken cancellationToken = default);
        Task<Result> ResetPasswordWithOtpAsync(string email, string otp, string newPassword, CancellationToken cancellationToken = default);
        Task<Result<bool>> CheckUserExistAsync(string identifier, CancellationToken cancellationToken = default);
    }
}
