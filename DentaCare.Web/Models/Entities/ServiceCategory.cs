using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Models.Entities;

/// <summary>A group of services, for example "Orthodontics" or "Cosmetic".</summary>
public class ServiceCategory : BaseEntity, ISoftDeletable
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation: one category has many services
    public ICollection<DentalService> Services { get; set; } = new List<DentalService>();

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}