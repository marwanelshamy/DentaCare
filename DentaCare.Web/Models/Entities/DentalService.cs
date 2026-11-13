using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Models.Entities;

/// <summary>A treatment the clinic offers, with its price and how long it takes.</summary>
public class DentalService : BaseEntity, ISoftDeletable
{
    public int CategoryId { get; set; }
    public ServiceCategory Category { get; set; } = null!;

    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string Slug { get; set; } = string.Empty;

    /// <summary>Price in EGP. decimal (not double) so money never has rounding errors.</summary>
    public decimal Price { get; set; }

    /// <summary>False means the site shows "Price on consultation" instead of the number.</summary>
    public bool ShowPrice { get; set; } = true;

    /// <summary>Length of the appointment. The slot engine in Phase 2 uses it.</summary>
    public int DurationMinutes { get; set; } = 30;

    /// <summary>False means patients cannot book it online (reception books it).</summary>
    public bool IsBookableOnline { get; set; } = true;

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}