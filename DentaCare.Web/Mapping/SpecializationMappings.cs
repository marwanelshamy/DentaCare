using DentaCare.Web.Models.Entities;
using DentaCare.Web.ViewModels.Admin.Specializations;

namespace DentaCare.Web.Mapping;

public static class SpecializationMappings
{
    public static SpecializationFormViewModel ToFormViewModel(this Specialization s) => new()
    {
        Id = s.Id,
        NameEn = s.NameEn,
        NameAr = s.NameAr,
        DescriptionEn = s.DescriptionEn,
        DescriptionAr = s.DescriptionAr,
        Slug = s.Slug,
        DisplayOrder = s.DisplayOrder,
        IsActive = s.IsActive
    };

    /// <summary>Copies form values onto an entity (new or existing). Id is never copied from the form.</summary>
    public static void ApplyFrom(this Specialization s, SpecializationFormViewModel m, string slug)
    {
        s.NameEn = m.NameEn.Trim();
        s.NameAr = m.NameAr.Trim();
        s.DescriptionEn = string.IsNullOrWhiteSpace(m.DescriptionEn) ? null : m.DescriptionEn.Trim();
        s.DescriptionAr = string.IsNullOrWhiteSpace(m.DescriptionAr) ? null : m.DescriptionAr.Trim();
        s.Slug = slug;
        s.DisplayOrder = m.DisplayOrder;
        s.IsActive = m.IsActive;
    }
}