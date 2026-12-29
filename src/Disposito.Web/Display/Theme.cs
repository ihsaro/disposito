namespace Disposito.Web.Display;

/// <summary>
/// Themes that can be chosen instead of the one of the system, as named by Bootstrap
/// </summary>
public static class Theme
{
    public const string Dark = "dark";
    public const string Light = "light";

    // Written by theme.js.
    private const string CookieName = "disposito-theme";

    extension(HttpContext context)
    {
        /// <summary>
        /// Theme that the user chose, or null to follow the one of the system
        /// </summary>
        public string? ChosenTheme =>
            context.Request.Cookies[CookieName] switch
            {
                Dark => Dark,
                Light => Light,
                _ => null,
            };

        /// <summary>
        /// Remembers the theme for another year, as Safari forgets after a week what a script saved
        /// </summary>
        public void KeepTheme()
        {
            // Sending a form can take long enough for another theme to be chosen in the meantime.
            if (context.ChosenTheme is not { } theme || !HttpMethods.IsGet(context.Request.Method))
                return;

            context.Response.Cookies.Append(
                CookieName,
                theme,
                new CookieOptions
                {
                    MaxAge = TimeSpan.FromDays(365),
                    SameSite = SameSiteMode.Lax,
                    Secure = context.Request.IsHttps,
                }
            );
        }
    }
}
