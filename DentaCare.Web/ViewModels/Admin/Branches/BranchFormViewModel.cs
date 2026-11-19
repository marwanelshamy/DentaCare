using System.ComponentModel.DataAnnotations;

namespace DentaCare.Web.ViewModels.Admin.Branches;

// Used for both Create and Edit. Id == 0 means create.
public class BranchFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string NameEn { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string NameAr { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string AddressEn { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string AddressAr { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    // E.164 format, e.g. +201000000000
    [StringLength(20)]
    [RegularExpression(@"^\+[1-9]\d{7,14}$", ErrorMessage = "Use E.164 format, e.g. +201000000000")]
    public string? WhatsAppE164 { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Range(0, 9999)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public List<BranchWorkingHourViewModel> WorkingHours { get; set; } = new();

    // Cross-field rule: an open day needs times, and open must be before close.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        for (var i = 0; i < WorkingHours.Count; i++)
        {
            var h = WorkingHours[i];
            if (h.IsClosed) continue;

            if (h.OpenTime is null || h.CloseTime is null)
                yield return new ValidationResult(
                    "Open and close times are required for an open day.",
                    new[] { $"WorkingHours[{i}].OpenTime" });
            else if (h.OpenTime >= h.CloseTime)
                yield return new ValidationResult(
                    "Open time must be before close time.",
                    new[] { $"WorkingHours[{i}].CloseTime" });
        }
    }
}