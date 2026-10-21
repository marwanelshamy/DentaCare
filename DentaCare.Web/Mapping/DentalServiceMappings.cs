using DentaCare.Web.Models.Entities;
using DentaCare.Web.ViewModels.Admin.DentalServices;

namespace DentaCare.Web.Mapping;

public static class DentalServiceMappings
{
    public static DentalServiceFormViewModel ToFormViewModel(this DentalService s) => new()
    {
        Id = s.Id,
        CategoryId = s.CategoryId,
        NameEn = s.NameEn,
        NameAr = s.NameAr,
        DescriptionEn = s.DescriptionEn,
        DescriptionAr = s.DescriptionAr,
        Slug = s.Slug,
        Price = s.Price,
        ShowPrice = s.ShowPrice,
        DurationMinutes = s.DurationMinutes,
        IsBookableOnline = s.IsBookableOnline,
        DisplayOrder = s.DisplayOrder,
        IsActive = s.IsActive
    };

    /// <summary>Copies form values onto an entity. Id and CategoryId's existence are validated by the service, not here.</summary>
    public static void ApplyFrom(this DentalService s, DentalServiceFormViewModel m, string slug)
    {
        s.CategoryId = m.CategoryId;
        s.NameEn = m.NameEn.Trim();
        s.NameAr = m.NameAr.Trim();
        s.DescriptionEn = string.IsNullOrWhiteSpace(m.DescriptionEn) ? null : m.DescriptionEn.Trim();
        s.DescriptionAr = string.IsNullOrWhiteSpace(m.DescriptionAr) ? null : m.DescriptionAr.Trim();
        s.Slug = slug;
        s.Price = m.Price;
        s.ShowPrice = m.ShowPrice;
        s.DurationMinutes = m.DurationMinutes;
        s.IsBookableOnline = m.IsBookableOnline;
        s.DisplayOrder = m.DisplayOrder;
        s.IsActive = m.IsActive;
    }
}