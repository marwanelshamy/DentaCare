namespace DentaCare.Web.Configuration;

public class UploadOptions
{
    public const string SectionName = "Uploads";

    public string PublicRoot { get; set; } = "wwwroot/uploads";
    public string PrivateRoot { get; set; } = "App_Data/uploads";
    public int MaxImageMb { get; set; } = 5;
    public string[] AllowedImageExtensions { get; set; } = { ".jpg", ".jpeg", ".png", ".webp" };
}