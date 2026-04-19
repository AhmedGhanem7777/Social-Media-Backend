
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SocialMediaApp.Application.Abstraction.Contracts.AuthServices;
using SocialMediaApp.Application.Abstraction.Contracts.FileService;
using SocialMediaApp.Application.Abstraction.JwtSetting;
using SocialMediaApp.Application.Abstraction.Results.Errors;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Auth;
using SocialMediaApp.Application.Helpers;
using SocialMediaApp.Application.Resources;
using SocialMediaApp.Application.Utilities;
using SocialMediaApp.Core.Contracts.UnitOfWork;
using SocialMediaApp.Core.Entities.Identity;
using SocialMediaApp.Core.Specifications.OTPs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SocialMediaApp.Infrastructure.Services.AuthServices
{
    public class AuthService(
        UserManager<ApplicationUser> _userManager, 
        SignInManager<ApplicationUser> _signInManager, 
        IOptions<JwtSettings> _jwtSettings, 
        IUnitOfWork _unitOfWork, 
        IMailService _mailService, 
        IConfiguration _configuration, 
        LocalizedUserErrors _userErrors, 
        IFileService _fileService,
        IStringLocalizer<SharedResource> _localizer) : IAuthService
    {
        // Authenticates a user by email/username and password, returning a JWT and refresh token.
        public async Task<Result<UserDto>> LoginUserAsync(LoginUserDto dto, CancellationToken cancellationToken = default)
        {

            // Identify user from identifier
            var normalizedIdentifier = dto.EmailOrUserName.ToUpperInvariant();
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedIdentifier || u.NormalizedUserName == normalizedIdentifier, cancellationToken);

            if (user is null)
                return Result.Failure<UserDto>(_userErrors.InvalidCredentials);

            // Block suspended accounts
            if (!user.IsActive)
                return Result.Failure<UserDto>(Error.Forbidden(_localizer["User.Suspended"]));

            // Validate credentials against sign-in manager
            var signInResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

            if (signInResult.IsNotAllowed)
                return Result.Failure<UserDto>(_userErrors.EmailNotConfirmed);

            if (signInResult.IsLockedOut)
                return Result.Failure<UserDto>(_userErrors.LockedUser);

            if (!signInResult.Succeeded)
                return Result.Failure<UserDto>(_userErrors.InvalidCredentials);

            // Generate authentication artifacts
            var token = await GenerateTokenAsync(user);

            var response = new UserDto
            {
                Token = token,
                Email = user.Email!,
                UserId = user.Id,
                ProfilePicture = user.ProfilePicture ?? "",
                Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "User",
                DisplayName = user.DisplayName,
                isActive = user.IsActive
            };

            // Link refresh token to the response
            await AssignRefreshTokenAsync(user, response);

            return Result.Success(response);
        }

        // Registers a new user with profile picture, default role, and sends confirmation email.
        public async Task<Result<string>> RegisterUserAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
        {
            var email = dto.Email?.Trim().ToLower();
            var username = dto.UserName?.Trim();

            if(dto.Password != dto.ConfirmPassword)
                return Result.Failure<string>(new Error("ValidationError", _localizer["PasswordsDoNotMatch"], ErrorType.BadRequest));

            // Handle optional profile picture upload
            var uploadedProfilePicture = await _fileService.UploadImageAsync(dto.ProfilePicture);

            var user = new ApplicationUser
            {
                DisplayName = dto.FirstName + " " + dto.LastName,
                Email = email,
                UserName = username,
                EmailConfirmed = false,
                ProfilePicture = uploadedProfilePicture.IsSuccess ? uploadedProfilePicture.Data : "",
                Role = "User"
            };

            // Persist the new user through UserManager
            var creationResult = await _userManager.CreateAsync(user, dto.Password);

            if (!creationResult.Succeeded)
            {
                if (creationResult.Errors.Any(e => e.Code == "DuplicateEmail"))
                    return Result.Failure<string>(_userErrors.DuplicatedEmail);

                if (creationResult.Errors.Any(e => e.Code == "DuplicateUserName"))
                    return Result.Failure<string>(_userErrors.DuplicatedUserName);

                var errors = string.Join(", ", creationResult.Errors.Select(e => e.Description));
                return Result.Failure<string>(new Error("User.CreationFailed", errors, ErrorType.BadRequest));
            }

            // Assign base user role
            await _userManager.AddToRoleAsync(user, "User");

            // Trigger asynchronous email verification flow
            await SendConfirmationEmailAsync(user, cancellationToken);

            return Result.Success("User registered successfully. Please check your email to confirm your account.");
        }

        // Checks if an email is already associated with an existing user account.
        public async Task<Result<bool>> CheckUserExistAsync(string identifier, CancellationToken cancellationToken = default)
        {
            var normalizedIdentifier = identifier.Trim().ToUpperInvariant();
            var exists = await _userManager.Users.AnyAsync(u => u.NormalizedEmail == normalizedIdentifier || u.NormalizedUserName == normalizedIdentifier, cancellationToken);
            if(exists)
                return Result.Success(true);
            return Result.Failure<bool>(_userErrors.DuplicatedEmail);
        }

        // Validates a refresh token and issues a new pair of JWT and refresh tokens.
        public async Task<Result<UserDto>> RefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default)
        {
            var userId = GetUserIdFromToken(token, validateLifetime: false);

            if (userId is null)
                return Result.Failure<UserDto>(_userErrors.InvalidJwtToken);

            // Fetch user and eagerly load RefreshTokens
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user is null)
                return Result.Failure<UserDto>(_userErrors.UserNotFound);

            // Check if user is locked out
            if (user.LockoutEnd > DateTime.UtcNow)
                return Result.Failure<UserDto>(_userErrors.LockedUser);

            var userRefreshToken = user.RefreshTokens.SingleOrDefault(x => x.Token == refreshToken && x.IsActive);

            if (userRefreshToken is null)
                return Result.Failure<UserDto>(_userErrors.InvalidRefreshToken);

            // Revoke current refresh token to prevent reuse
            userRefreshToken.RevokedOn = DateTime.UtcNow;

            // Generate authentication artifacts
            var newToken = await GenerateTokenAsync(user);
            var newRefreshToken = GenerateRefreshToken();
            
            user.RefreshTokens.Add(newRefreshToken);

            // Cleanup: remove expired & revoked tokens to prevent table bloat
            var staleTokens = user.RefreshTokens.Where(t => !t.IsActive && t.Token != newRefreshToken.Token).ToList();
            foreach (var staleToken in staleTokens)
                user.RefreshTokens.Remove(staleToken);

            await _userManager.UpdateAsync(user);

            // Build fresh authentication response
            var response = new UserDto
            {
                UserId = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email!,
                Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "User",
                Token = newToken,
                RefreshToken = newRefreshToken.Token,
                RefreshTokenExpiration = newRefreshToken.ExpiresOn
            };

            return Result.Success(response);
        }

        // Immediately invalidates a specific refresh token.
        public async Task<Result> RevokeTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default)
        {
            var userId = GetUserIdFromToken(token);

            if (userId is null)
                return Result.Failure(_userErrors.InvalidJwtToken);

            // Fetch user and eagerly load RefreshTokens
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user is null)
                return Result.Failure(_userErrors.UserNotFound);

            var userRefreshToken = user.RefreshTokens.SingleOrDefault(x => x.Token == refreshToken && x.IsActive);

            if (userRefreshToken is null)
                return Result.Failure(_userErrors.InvalidRefreshToken);

            // Explicit revocation
            userRefreshToken.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result.Success(true);
        }

        // Updates user password and terminates all other active sessions for security.
        public async Task<Result> ChangePasswordAsync(ClaimsPrincipal userPrincipal, ChangePasswordDto dto, CancellationToken cancellationToken = default)
        {
            // Preliminary validations for request body
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                return Result.Failure(new Error("ValidationError", _localizer["Validation.CurrentPasswordRequired"], ErrorType.BadRequest));

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
                return Result.Failure(new Error("ValidationError", _localizer["Validation.NewPasswordRequired"], ErrorType.BadRequest));

            if (string.IsNullOrWhiteSpace(dto.ConfirmNewPassword))
                return Result.Failure(new Error("ValidationError", _localizer["Validation.ConfirmNewPasswordRequired"], ErrorType.BadRequest));

            if (dto.NewPassword != dto.ConfirmNewPassword)
                return Result.Failure(new Error("ValidationError", _localizer["PasswordsDoNotMatch"], ErrorType.BadRequest));

            // Verify authorized user
            var user = await _userManager.GetUserAsync(userPrincipal);
            if (user is null)
                return Result.Failure(new Error("Unauthorized", _localizer["User.NotFound"], ErrorType.Unauthorized));

            // Apply password change via identity provider
            var identityResult = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!identityResult.Succeeded)
            {
                var errors = string.Join("; ", identityResult.Errors.Select(e => e.Description));
                return Result.Failure(new Error("ChangePasswordFailed", errors, ErrorType.BadRequest));
            }

            // Flush identity store caches and security stamps
            await _userManager.UpdateSecurityStampAsync(user);
            await _signInManager.RefreshSignInAsync(user);

            // Invalidate all tokens to force re-authentication from all devices
            foreach (var rt in user.RefreshTokens.Where(t => t.IsActive))
                rt.RevokedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return Result.Success(_localizer["User.PasswordChanged"]);
        }

        // Email Confirmation
        public async Task<Result> ConfirmEmailAsync(string token, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
                return Result.Failure(new Error("ValidationError", "Token is required.", ErrorType.BadRequest));

            string email;
            string decodedToken;
            try
            {
                var unescaped = Uri.UnescapeDataString(token);
                var payload = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(unescaped));

                var separatorIndex = payload.IndexOf(':');
                if (separatorIndex < 0)
                    throw new FormatException("Invalid payload format.");

                email = payload[..separatorIndex];
                decodedToken = payload[(separatorIndex + 1)..];
            }
            catch (Exception)
            {
                return Result.Failure(new Error("InvalidToken", "Invalid confirmation token.", ErrorType.BadRequest));
            }

            if (string.IsNullOrWhiteSpace(email))
                return Result.Failure(new Error("InvalidToken", "Token does not contain email.", ErrorType.BadRequest));

            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Failure(_userErrors.UserNotFound);

            if (user.EmailConfirmed)
                return Result.Failure(_userErrors.EmailAlreadyConfirmed);

            var identityResult = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!identityResult.Succeeded)
            {
                var combinedErrors = string.Join("; ", identityResult.Errors.Select(e => e.Description));
                return Result.Failure(new Error("ConfirmEmailFailed", combinedErrors, ErrorType.BadRequest));
            }

            return Result.Success(_localizer["User.EmailConfirmed"]);
        }

        // Generates and sends a numeric OTP for password reset, invalidating previous attempts.
        public async Task<Result> SendResetPasswordOtpAsync(string email, CancellationToken cancellationToken = default)
        {
            // Locate user by email
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return Result.Failure(_userErrors.UserNotFound);

            var otpRepository = _unitOfWork.GetRepository<PasswordResetOtp, Guid>();

            // Clean up existing pending OTPs for this user
            var otpSpec = new OldOTPSpecification(user.Id);
            var oldOtps = await otpRepository.GetAllWithSpecAsync(otpSpec, cancellationToken: cancellationToken);
            foreach (var oldOtp in oldOtps)
                oldOtp.IsUsed = true;

            // Create and persist secure OTP record
            var otpCode = GenerateOtp();

            var otpEntity = new PasswordResetOtp
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                OtpHash = HashOtp(otpCode),
                ExpiryDate = DateTime.UtcNow.AddMinutes(5)
            };

            await otpRepository.AddAsync(otpEntity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
                return Result.Failure(new Error("OTPGenerationFailed", _localizer["User.OTPGenerationFailed"], ErrorType.InternalServerError));

            // Dispatch OTP via email service
            var mail = new Email
            {
                To = email,
                Subject = "Reset Password OTP",
                Body = $"""
           <h3>Password Reset Code</h3>
           <p>Your OTP is:</p>
           <h2>{otpCode}</h2>
           <p>This code will expire in <b>5 minutes</b>.</p>
           """
            };

            await _mailService.SendAsync(mail, cancellationToken);

            return Result.Success(_localizer["User.ResetPasswordOtpSent"]);
        }

        // Resets user password after verifying the provided OTP and its validity.
        public async Task<Result> ResetPasswordWithOtpAsync(string email, string otp, string newPassword, CancellationToken cancellationToken = default)
        {
            // Identify target user
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
                return Result.Failure(new Error("InvalidOperation", _localizer["User.ResetPasswordFailed"], ErrorType.BadRequest));

            // Verify OTP hash against active records
            var hashedOtp = HashOtp(otp);
            var otpRepository = _unitOfWork.GetRepository<PasswordResetOtp, Guid>();

            var activeOtpSpec = new ActiveOTPSpecifications(user.Id, hashedOtp);

            var otps = await otpRepository.GetAllWithSpecAsync(activeOtpSpec, cancellationToken: cancellationToken);
            var otpEntity = otps.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (otpEntity is null)
                return Result.Failure(new Error("InvalidOtp", _localizer["User.InvalidOtp"], ErrorType.BadRequest));

            // Consume the OTP
            otpEntity.IsUsed = true;

            // Apply password reset through identity security flow
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!resetResult.Succeeded)
            {
                var errors = string.Join("; ", resetResult.Errors.Select(e => e.Description));
                return Result.Failure(new Error("ResetFailed", errors, ErrorType.BadRequest));
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return Result.Success(_localizer["User.PasswordResetSuccess"]);
        }

        // Generates a cryptographically secure random refresh token.
        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = RandomNumberGenerator.GetBytes(32);
            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                ExpiresOn = DateTime.UtcNow.AddDays(10),
                CreatedOn = DateTime.UtcNow
            };
        }

        // Attaches an existing active refresh token or creates a new one for the user response.
        private async Task AssignRefreshTokenAsync(ApplicationUser user, UserDto response)
        {
            var activeRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
            if (activeRefreshToken is not null)
            {
                response.RefreshToken = activeRefreshToken.Token;
                response.RefreshTokenExpiration = activeRefreshToken.ExpiresOn;
            }
            else
            {
                var refreshToken = GenerateRefreshToken();
                response.RefreshToken = refreshToken.Token;
                response.RefreshTokenExpiration = refreshToken.ExpiresOn;
                user.RefreshTokens.Add(refreshToken);
                await _userManager.UpdateAsync(user);
            }
        }

        // Constructs a JWT token with claims, roles, and signature.
        private async Task<string> GenerateTokenAsync(ApplicationUser user)
        {
            // Collect private user claims and identity roles
            var userClaims = await _userManager.GetClaimsAsync(user);
            var rolesAsClaims = new List<Claim>();

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                rolesAsClaims.Add(new Claim(ClaimTypes.Role, role));

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email!),
            }.Union(userClaims)
             .Union(rolesAsClaims);

            // Sign token with HMAC-SHA256
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var tokenObj = new JwtSecurityToken(
                issuer: _jwtSettings.Value.Issuer,
                audience: _jwtSettings.Value.Audience,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.Value.ExpiryMinutes),
                claims: claims,
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenObj);
        }

        // Prepares and sends a secure email confirmation link to a new user.
        private async Task SendConfirmationEmailAsync(ApplicationUser user, CancellationToken cancellationToken = default)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var payload = $"{user.Email}:{token}";
            var encodedPayload = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(payload));
            var urlSafePayload = Uri.EscapeDataString(encodedPayload);

            var baseUrl = _configuration["App:BaseUrl"];
            var confirmationLink = $"{baseUrl}/api/Account/confirm-email?token={urlSafePayload}";

            await _mailService.SendAsync(new Email
            {
                To = user.Email!,
                Subject = "Confirm Your Email",
                Body = $"Please confirm your email by clicking the link:<br><a href=\"{confirmationLink}\">{confirmationLink}</a>"
            }, cancellationToken);
        }

        // Generates a 6-digit numeric OTP.
        private static string GenerateOtp()
        => RandomNumberGenerator.GetInt32(100000, 999999).ToString();

        // Performs a secure one-way SHA256 hash on an OTP code.
        private static string HashOtp(string otp)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
            return Convert.ToBase64String(bytes);
        }

        private string? GetUserIdFromToken(string token, bool validateLifetime = true)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.Key));

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    IssuerSigningKey = symmetricSecurityKey,
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = validateLifetime,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                return jwtToken.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
