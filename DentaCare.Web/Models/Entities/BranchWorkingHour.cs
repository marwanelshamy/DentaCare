using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Models.Entities;

/// <summary>One day's opening hours for a branch. IsClosed = true means the branch is shut that day.</summary>
public class BranchWorkingHour : BaseEntity, ISoftDeletable
{
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }

    public bool IsClosed { get; set; }

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
}