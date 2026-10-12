namespace DentaCare.Web.Models.Common;

/// <summary>Entities that are never physically deleted (medical and business records).</summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAtUtc { get; set; }
}
