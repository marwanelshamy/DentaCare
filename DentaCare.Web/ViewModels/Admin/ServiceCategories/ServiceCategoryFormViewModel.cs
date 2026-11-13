using System.ComponentModel.DataAnnotations;

namespace DentaCare.Web.ViewModels.Admin.ServiceCategories;

public class ServiceCategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Cat_NameEn")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(100, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Cat_NameAr")]
    public string NameAr { get; set; } = string.Empty;

    /// <summary>Optional. If empty, it is generated from the English name.</summary>
    [StringLength(120, ErrorMessage = "Validation_MaxLength")]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Validation_Slug")]
    [Display(Name = "Cat_Slug")]
    public string? Slug { get; set; }

    [Range(0, 9999, ErrorMessage = "Validation_Range")]
    [Display(Name = "Cat_DisplayOrder")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Cat_IsActive")]
    public bool IsActive { get; set; } = true;
}