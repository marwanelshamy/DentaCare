namespace DentaCare.Web.ViewModels.Admin.ServiceCategories;

public class ServiceCategoryListItemViewModel
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }

    /// <summary>How many (not deleted) services are inside this category. Shown in the list.</summary>
    public int ServicesCount { get; set; }
}