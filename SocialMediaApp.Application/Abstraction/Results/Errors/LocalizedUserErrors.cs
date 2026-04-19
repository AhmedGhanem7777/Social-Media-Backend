using Microsoft.Extensions.Localization;
using SocialMediaApp.Application.Resources;

namespace SocialMediaApp.Application.Abstraction.Results.Errors;
public record LocalizedUserErrors(IStringLocalizer<SharedResource> _localizer)
{
    public readonly Error InvalidCredentials =
        new("User.InvalidCredentials", _localizer["InvalidCredentials"], ErrorType.Unauthorized);

    public readonly Error DisabledUser =
        new("User.DisabledUser", _localizer["DisabledUser"], ErrorType.Unauthorized);

    public readonly Error LockedUser =
        new("User.LockedUser", _localizer["LockedUser"], ErrorType.Unauthorized);

    public readonly Error InvalidJwtToken =
        new("User.InvalidJwtToken", _localizer["InvalidJwtToken"], ErrorType.Unauthorized);

    public readonly Error InvalidRefreshToken =
        new("User.InvalidRefreshToken", _localizer["InvalidRefreshToken"], ErrorType.Unauthorized);

    public readonly Error DuplicatedEmail =
        new("User.DuplicatedEmail", _localizer["DuplicatedEmail"], ErrorType.Conflict);

    public readonly Error DuplicatedUserName =
        new("User.DuplicatedUserName", _localizer["DuplicatedUserName"], ErrorType.Conflict);

    public readonly Error EmailNotConfirmed =
        new("User.EmailNotConfirmed", _localizer["EmailNotConfirmed"], ErrorType.Unauthorized);

    public readonly Error EmailNotActive =
        new("User.EmailNotActive", _localizer["EmailNotActive"], ErrorType.Unauthorized);

    public readonly Error InvalidCode =
        new("User.InvalidCode", _localizer["InvalidCode"], ErrorType.Unauthorized);

    public readonly Error DuplicatedConfirmation =
        new("User.DuplicatedConfirmation", _localizer["DuplicatedConfirmation"], ErrorType.BadRequest);

    public readonly Error UserNotFound =
        new("User.UserNotFound", _localizer["UserNotFound"], ErrorType.NotFound);

    public readonly Error InvalidRoles =
        new("Role.InvalidRoles", _localizer["InvalidRoles"], ErrorType.BadRequest);

    // Validation errors for registration
    public readonly Error MissingEmail =
        new("User.MissingEmail", _localizer["MissingEmail"], ErrorType.BadRequest);

    public readonly Error MissingUserName =
        new("User.MissingUserName", _localizer["MissingUserName"], ErrorType.BadRequest);

    public readonly Error MissingPassword =
        new("User.MissingPassword", _localizer["MissingPassword"], ErrorType.BadRequest);

    public readonly Error EmailAlreadyConfirmed =
        new("EmailAlreadyConfirmed", _localizer["EmailAlreadyConfirmed"], ErrorType.BadRequest);

    public readonly Error InvalidEmail =
        new("User.InvalidEmail", _localizer["InvalidEmail"], ErrorType.BadRequest);

    public readonly Error WeakPassword =
        new("User.WeakPassword", _localizer["WeakPassword"], ErrorType.BadRequest);

    public readonly Error PasswordsDoNotMatch =
        new("User.PasswordsDoNotMatch", _localizer["PasswordsDoNotMatch"], ErrorType.BadRequest);

}

