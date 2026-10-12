namespace DentaCare.Web.Configuration;

public class ClinicOptions
{
    public const string SectionName = "Clinic";

    public string DefaultCulture { get; set; } = "ar";
    public string[] SupportedCultures { get; set; } = { "ar", "en" };
}