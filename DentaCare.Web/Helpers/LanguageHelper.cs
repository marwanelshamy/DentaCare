using System.Globalization;

namespace DentaCare.Web.Helpers;

public static class LanguageHelper
{
    /// <summary>
    /// Maps the URL language ("ar" / "en") to a full culture.
    /// ar-EG gives Egyptian formatting and the Gregorian calendar (plain "ar" can pick other regions' defaults).
    /// </summary>
    public static string ToCultureName(string? lang) => lang?.ToLowerInvariant() switch
    {
        "en" => "en-GB",   // day/month/year, which is what Egyptian users expect
        _ => "ar-EG"
    };

    public static string CurrentLanguage => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    public static bool IsRtl => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
}