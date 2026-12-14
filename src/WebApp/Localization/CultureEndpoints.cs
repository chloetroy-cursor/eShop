using Microsoft.AspNetCore.Localization;

namespace eShop.WebApp.Localization;

public static class CultureEndpoints
{
    public static void MapCultureEndpoints(this WebApplication app)
    {
        app.MapGet("/culture/set", SetCulture);
    }

    private static IResult SetCulture(HttpContext httpContext, string? culture, string? redirectUri)
    {
        if (!SupportedCultures.IsSupported(culture))
        {
            return Results.BadRequest();
        }

        httpContext.Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                Path = "/",
            });

        return Results.LocalRedirect(ToLocalRedirect(redirectUri));
    }

    private static string ToLocalRedirect(string? redirectUri)
    {
        if (string.IsNullOrEmpty(redirectUri)
            || redirectUri[0] != '/'
            || redirectUri.StartsWith("//", StringComparison.Ordinal)
            || redirectUri.StartsWith("/\\", StringComparison.Ordinal))
        {
            return "/";
        }

        return redirectUri;
    }
}
