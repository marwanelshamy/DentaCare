namespace DentaCare.Web.ViewModels.Admin.DentalServices;

public class DentalServiceListItemViewModel
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string CategoryNameEn { get; set; } = string.Empty;
    public string CategoryNameAr { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool ShowPrice { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsBookableOnline { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}