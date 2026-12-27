namespace Disposito.Web.Display;

public static class Toast
{
    // Read by toast.js.
    private const string CookieName = "disposito-toast";

    extension(HttpContext context)
    {
        /// <summary>
        /// Tells the user that something succeeded, whether another page opens next or not
        /// </summary>
        public void ShowToast(string message) =>
            context.Response.Cookies.Append(
                CookieName,
                message,
                new CookieOptions
                {
                    // Removed as soon as it is shown. If it never is, it must not come up much later.
                    MaxAge = TimeSpan.FromMinutes(1),
                    SameSite = SameSiteMode.Lax,
                    Secure = context.Request.IsHttps,
                }
            );
    }
}
