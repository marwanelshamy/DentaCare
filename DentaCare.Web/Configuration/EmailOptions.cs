namespace DentaCare.Web.Configuration;

public class EmailOptions
{
    public const string SectionName = "Email";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool UseStartTls { get; set; } = true;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // comes from User Secrets, never from appsettings.json
    public string FromName { get; set; } = "DentaCare";
    public string FromAddress { get; set; } = string.Empty;
}