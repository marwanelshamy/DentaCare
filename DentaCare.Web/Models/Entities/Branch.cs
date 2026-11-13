using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Models.Entities;

/// <summary>A physical clinic location. Even a single-branch clinic gets one row here.</summary>
public class Branch : BaseEntity, ISoftDeletable
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;

    public string AddressEn { get; set; } = string.Empty;
    public string AddressAr { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
    public string? WhatsAppE164 { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<BranchWorkingHour> WorkingHours { get; set; } = new List<BranchWorkingHour>();

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}