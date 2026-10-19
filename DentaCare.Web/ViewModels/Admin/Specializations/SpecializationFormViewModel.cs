using System.ComponentModel.DataAnnotations;

namespace DentaCare.Web.ViewModels.Admin.Specializations;

public class SpecializationFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Spec_NameEn")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Spec_NameAr")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Spec_DescriptionEn")]
    public string? DescriptionEn { get; set; }

    [StringLength(1000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Spec_DescriptionAr")]
    public string? DescriptionAr { get; set; }

    /// <summary>Optional. If empty, it is generated from the English name.</summary>
    [StringLength(120, ErrorMessage = "Validation_MaxLength")]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Validation_Slug")]
    [Display(Name = "Spec_Slug")]
    public string? Slug { get; set; }

    [Range(0, 9999, ErrorMessage = "Validation_Range")]
    [Display(Name = "Spec_DisplayOrder")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Spec_IsActive")]
    public bool IsActive { get; set; } = true;
}