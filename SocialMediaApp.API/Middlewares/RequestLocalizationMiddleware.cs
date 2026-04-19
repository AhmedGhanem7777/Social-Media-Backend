using System.Globalization;

namespace SocialMediaApp.API.Middlewares
{
    public class UserRequestLocalizationMiddleware : IMiddleware
    {
        private readonly string[] _supportedLanguages = { "en", "ar" };
        private const string DefaultLanguage = "en";

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            string selectedLanguage = DefaultLanguage;

            if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
            {
                var langClaim = context.User.Claims.FirstOrDefault(c => c.Type == "lang")?.Value;
                if (!string.IsNullOrEmpty(langClaim) && _supportedLanguages.Contains(langClaim))
                    selectedLanguage = langClaim;
            }

            if (selectedLanguage == DefaultLanguage)
            {
                var acceptLangHeader = context.Request.Headers["Accept-Language"].ToString();
                if (!string.IsNullOrEmpty(acceptLangHeader))
                {
                    var lang = acceptLangHeader.Split(',')[0].Trim().ToLower();
                    if (_supportedLanguages.Contains(lang))
                        selectedLanguage = lang;
                }
            }

            var culture = new CultureInfo(selectedLanguage);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            context.Items["CurrentLanguage"] = selectedLanguage;

            await next(context);
        }
    }
}
