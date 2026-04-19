using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMediaApp.Application.Abstraction.Contracts.AuthServices;
using SocialMediaApp.Application.Abstraction.Results.Pattern;
using SocialMediaApp.Application.DTOs.Auth;
using Swashbuckle.AspNetCore.Annotations;

namespace SocialMediaApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAuthService _authService) : ControllerBase
    {
        [HttpPost("register")]
        [SwaggerOperation(Summary = "Register a new user", Description = "Creates a new user account and sends a confirmation email.")]
        [SwaggerResponse(200, "User registered successfully", typeof(Result<string>))]
        [SwaggerResponse(400, "Invalid input or duplicated email/username", typeof(Result<string>))]
        public async Task<ActionResult<Result<string>>> Register([FromForm] RegisterUserDto dto, CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterUserAsync(dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
            //if (!result.IsSuccess)
            //    return StatusCode((int)result.Error!.StatusCode!, result);

            //if (!string.IsNullOrEmpty(result.Data?.RefreshToken))
            //    SetRefreshTokenInCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);

            //return Ok(new {isSuccess = true, data = "User registered successfully. Please check your email to confirm your account." });
        }

        [HttpPost("login")]
        [SwaggerOperation(Summary = "User login", Description = "Authenticates a user and returns a JWT token.")]
        [SwaggerResponse(200, "Login successful", typeof(Result<UserDto>))]
        [SwaggerResponse(401, "Invalid credentials or account issues", typeof(Result<UserDto>))]
        public async Task<ActionResult<Result<UserDto>>> Login([FromBody] LoginUserDto dto, CancellationToken cancellationToken)
        {
            var result = await _authService.LoginUserAsync(dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
            //if (!result.IsSuccess)
            //    return StatusCode((int)result.Error!.StatusCode!, result);

            //if (!string.IsNullOrEmpty(result.Data?.RefreshToken))
            //    SetRefreshTokenInCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);

            //return Ok(result);
        }

        [HttpGet("exist-user/{identifier}")]
        [SwaggerOperation(Summary = "Check if email exists", Description = "Checks if a user with the specified email already exists.")]
        [SwaggerResponse(200, "Email existence checked successfully", typeof(Result<bool>))]
        public async Task<ActionResult<Result<bool>>> CheckEmailExistence(string identifier)
        {
            var result = await _authService.CheckUserExistAsync(identifier);
            return Ok(result);
        }

        //[HttpGet("refreshToken")]
        //[SwaggerOperation(Summary = "Refresh JWT token", Description = "Uses the refresh token from cookies to generate a new JWT.")]
        //[SwaggerResponse(200, "Token refreshed successfully", typeof(Result<UserDto>))]
        //[SwaggerResponse(400, "Refresh token is required!", typeof(Result<UserDto>))]
        //public async Task<ActionResult<Result<UserDto>>> RefreshToken()
        //{
        //    var refreshToken = Request.Cookies["refreshToken"];

        //    if (string.IsNullOrEmpty(refreshToken))
        //        return BadRequest("Refresh token is required!");

        //    var result = await _authService.RefreshTokenAsync(refreshToken);

        //    if (!result.IsSuccess)
        //        return StatusCode((int)result.Error!.StatusCode!, result);

        //    if (!string.IsNullOrEmpty(result.Data?.RefreshToken))
        //        SetRefreshTokenInCookie(result.Data.RefreshToken, result.Data.RefreshTokenExpiration);

        //    return Ok(result);
        //}

        //[HttpPost("revokeToken")]
        //[SwaggerOperation(Summary = "Revoke a refresh token", Description = "Revokes the specified refresh token or the one from cookies.")]
        //[SwaggerResponse(200, "Token revoked successfully")]
        //[SwaggerResponse(400, "Token is required!", typeof(Result))]
        //public async Task<ActionResult> RevokeToken([FromBody] RevokeTokenDto revokeTokenDto)
        //{
        //    var token = revokeTokenDto.Token ?? Request.Cookies["refreshToken"];
        //    if (string.IsNullOrEmpty(token))
        //        return BadRequest("Token is required!");

        //    var result = await _authService.RevokeTokenAsync(token);
        //    if (!result.IsSuccess)
        //        return StatusCode((int)result.Error!.StatusCode!, result);

        //    Response.Cookies.Delete("refreshToken");

        //    return Ok();
        //}

        // Refresh token
        [HttpPost("refresh")]
        [SwaggerOperation(Summary = "Refresh access token", Description = "Generates a new access token using a valid refresh token.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Token refreshed successfully", typeof(Result))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid token or refresh token")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
        public async Task<ActionResult<Result>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var authResult = await _authService.RefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);
            return authResult.IsSuccess ? Ok(authResult) : StatusCode((int)authResult.Error!.StatusCode!, authResult);
        }

        // Revoke refresh token => log out
        [HttpPost("revoke-refresh-token")]
        [SwaggerOperation(Summary = "Revoke refresh token", Description = "Revokes a refresh token, effectively logging the user out.")]
        [SwaggerResponse(StatusCodes.Status200OK, "Token revoked successfully", typeof(Result))]
        [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid request")]
        [SwaggerResponse(StatusCodes.Status401Unauthorized, "Unauthorized access")]
        [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
        public async Task<ActionResult<Result>> RevokeRefreshToken([FromBody] RevokeTokenDto request, CancellationToken cancellationToken)
        {
            var result = await _authService.RevokeTokenAsync(request.Token, request.RefreshToken, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
        }


        [HttpPost("forgot-password")]
        [SwaggerOperation(Summary = "Request password reset", Description = "Sends an OTP to the user's email for password reset.")]
        [SwaggerResponse(200, "OTP sent successfully", typeof(Result))]
        [SwaggerResponse(404, "User not found", typeof(Result))]
        public async Task<ActionResult<Result>> ForgotPassword([FromBody] ForgotPasswordDto dto, CancellationToken cancellationToken)
        {
            var result = await _authService.SendResetPasswordOtpAsync(dto.Email, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
        }

        
        [HttpPut("reset-password")]
        [SwaggerOperation(Summary = "Reset password", Description = "Resets the user's password using the OTP sent to their email.")]
        [SwaggerResponse(200, "Password reset successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid OTP or reset failed", typeof(Result))]
        public async Task<ActionResult<Result>> ResetPassword([FromBody] ResetPasswordWithOtpDto dto, CancellationToken cancellationToken)
        {
            var result = await _authService.ResetPasswordWithOtpAsync(dto.Email, dto.Otp, dto.NewPassword, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
        }

        
        [Authorize]
        [HttpPut("change-password")]
        [SwaggerOperation(Summary = "Change password", Description = "Changes the authenticated user's password.")]
        [SwaggerResponse(200, "Password changed successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid input or change failed", typeof(Result))]
        [SwaggerResponse(401, "Unauthorized")]
        public async Task<ActionResult<Result>> ChangePassword([FromBody] ChangePasswordDto dto, CancellationToken cancellationToken)
        {
            var result = await _authService.ChangePasswordAsync(User, dto, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
        }

        
        [HttpGet("confirm-email")]
        [SwaggerOperation(Summary = "Confirm email", Description = "Confirms the user's email using the token sent to them.")]
        [SwaggerResponse(200, "Email confirmed successfully", typeof(Result))]
        [SwaggerResponse(400, "Invalid token or confirmation failed", typeof(Result))]
        public async Task<ActionResult<Result>> ConfirmEmail([FromQuery] string token, CancellationToken cancellationToken)
        {
            var result = await _authService.ConfirmEmailAsync(token, cancellationToken);
            return result.IsSuccess ? Ok(result) : StatusCode((int)result.Error!.StatusCode!, result);
        }

        // Helper method to set refresh token in HttpOnly cookie
        //private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        //{
        //    var cookieoptions = new CookieOptions
        //    {
        //        HttpOnly = true,
        //        Secure = true,
        //        SameSite = SameSiteMode.Strict,
        //        Expires = expires.ToLocalTime()
        //    };

        //    Response.Cookies.Append("refreshToken", refreshToken, cookieoptions);
        //}
    }
}
