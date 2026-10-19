using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Models.Entities;

/// <summary>A dental specialty such as Orthodontics. Doctors will be linked to specializations later.</summary>
public class Specialization : BaseEntity, ISoftDeletable
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }

    /// <summary>URL-friendly name, for example "orthodontics". Used in public SEO links.</summary>
    public string Slug { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    /// <summary>Hidden from the public site when false.</summary>
    public bool IsActive { get; set; } = true;

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}