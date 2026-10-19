using System.Text.RegularExpressions;

namespace DentaCare.Web.Helpers;

public static class SlugHelper
{
    /// <summary>"Root Canal (Endo)" becomes "root-canal-endo". Arabic-only text returns an empty string.</summary>
    public static string Generate(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var slug = text.Trim().ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");   // remove everything except letters, digits, spaces, dashes
        slug = Regex.Replace(slug, @"[\s-]+", "-");        // collapse spaces and repeated dashes
        return slug.Trim('-');
    }
}