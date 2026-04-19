using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaApp.Application.Abstraction.Contracts.Translation
{
    public interface ITranslationService
    {
        Task<string?> TranslateAsync(string text, string from, string to);
    }
}
