namespace DentaCare.Web.Configuration;

public class WhatsAppOptions
{
    public const string SectionName = "WhatsApp";

    /// <summary>Clinic number in international format, e.g. +201001234567</summary>
    public string ClinicNumberE164 { get; set; } = string.Empty;
}