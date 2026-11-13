using DentaCare.Web.Models.Entities;
using DentaCare.Web.ViewModels.Admin.ServiceCategories;

namespace DentaCare.Web.Mapping;

public static class ServiceCategoryMappings
{
    public static ServiceCategoryFormViewModel ToFormViewModel(this ServiceCategory c) => new()
    {
        Id = c.Id,
        NameEn = c.NameEn,
        NameAr = c.NameAr,
        Slug = c.Slug,
        DisplayOrder = c.DisplayOrder,
        IsActive = c.IsActive
    };

    /// <summary>Copies form values onto an entity. Id is never copied from the form.</summary>
    public static void ApplyFrom(this ServiceCategory c, ServiceCategoryFormViewModel m, string slug)
    {
        c.NameEn = m.NameEn.Trim();
        c.NameAr = m.NameAr.Trim();
        c.Slug = slug;
        c.DisplayOrder = m.DisplayOrder;
        c.IsActive = m.IsActive;
    }
}