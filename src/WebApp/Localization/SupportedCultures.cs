using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Localization;

namespace eShop.WebApp.Localization;

public sealed record SupportedCulture(string Code, string NativeName, bool IsRightToLeft)
{
    public string Dir => IsRightToLeft ? "rtl" : "ltr";
}

public static class SupportedCultures
{
    public static readonly SupportedCulture Default = new("en", "English", IsRightToLeft: false);

    public static readonly IReadOnlyList<SupportedCulture> All =
    [
        Default,
        new("es", "Español", IsRightToLeft: false),
        new("fr", "Français", IsRightToLeft: false),
        new("ar", "العربية", IsRightToLeft: true),
    ];

    public static bool IsSupported([NotNullWhen(true)] string? code)
        => code is not null && All.Any(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

    public static SupportedCulture Find(string? name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return Default;
        }

        foreach (var culture in All)
        {
            if (name.Equals(culture.Code, StringComparison.OrdinalIgnoreCase)
                || name.StartsWith(culture.Code + "-", StringComparison.OrdinalIgnoreCase))
            {
                return culture;
            }
        }

        return Default;
    }

    public static RequestLocalizationOptions CreateRequestLocalizationOptions()
    {
        var codes = All.Select(c => c.Code).ToArray();
        var options = new RequestLocalizationOptions();
        options.SetDefaultCulture(Default.Code);
        options.AddSupportedCultures(codes);
        options.AddSupportedUICultures(codes);
        options.RequestCultureProviders =
        [
            new CookieRequestCultureProvider(),
            new AcceptLanguageHeaderRequestCultureProvider(),
        ];
        return options;
    }
}
