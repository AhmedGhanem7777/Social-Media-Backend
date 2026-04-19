using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaApp.Application.Abstraction.Contracts.LoggedInUserService
{
    public interface ILoggedInUserService
    {
        string? UserId { get; }
    }
}
