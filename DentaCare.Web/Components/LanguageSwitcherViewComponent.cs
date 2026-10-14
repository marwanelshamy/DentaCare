using System.Globalization;
using DentaCare.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DentaCare.Web.Components;

public record LanguageSwitcherModel(string TargetLanguage, string Label, string Url);

public class LanguageSwitcherViewComponent : ViewComponent
{
    private readonly ClinicOptions _clinic;

    public LanguageSwitcherViewComponent(IOptions<ClinicOptions> clinic)
    {
        _clinic = clinic.Value;
    }

    public IViewComponentResult Invoke()
    {
        var current = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var target = current == "ar" ? "en" : "ar";
        var label = target == "ar" ? "العربية" : "English";

        var segments = (Request.Path.Value ?? "/")
            .Split('/', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        // Replace the language segment, or add it if the URL does not have one
        if (segments.Count > 0 && _clinic.SupportedCultures.Contains(segments[0], StringComparer.OrdinalIgnoreCase))
            segments[0] = target;
        else
            segments.Insert(0, target);

        var url = "/" + string.Join('/', segments) + Request.QueryString;

        return View(new LanguageSwitcherModel(target, label, url));
    }
}