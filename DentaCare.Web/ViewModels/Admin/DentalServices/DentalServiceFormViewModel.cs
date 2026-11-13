using System.ComponentModel.DataAnnotations;
using DentaCare.Web.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DentaCare.Web.ViewModels.Admin.DentalServices;

public class DentalServiceFormViewModel
{
    public int Id { get; set; }

    // 0 means "nothing selected", so Range(1, ...) forces the admin to pick a category
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Required")]
    [Display(Name = "Svc_Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Svc_NameEn")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(150, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Svc_NameAr")]
    public string NameAr { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Svc_DescriptionEn")]
    public string? DescriptionEn { get; set; }

    [StringLength(2000, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Svc_DescriptionAr")]
    public string? DescriptionAr { get; set; }

    /// <summary>Optional. If empty, it is generated from the English name.</summary>
    [StringLength(170, ErrorMessage = "Validation_MaxLength")]
    [RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Validation_Slug")]
    [Display(Name = "Svc_Slug")]
    public string? Slug { get; set; }

    [Range(0, 10000000, ErrorMessage = "Validation_Range")]
    [Display(Name = "Svc_Price")]
    public decimal Price { get; set; }

    [Display(Name = "Svc_ShowPrice")]
    public bool ShowPrice { get; set; } = true;

    [Range(5, 480, ErrorMessage = "Validation_Range")]
    [Display(Name = "Svc_Duration")]
    public int DurationMinutes { get; set; } = 30;

    [Display(Name = "Svc_BookableOnline")]
    public bool IsBookableOnline { get; set; } = true;

    [Range(0, 9999, ErrorMessage = "Validation_Range")]
    [Display(Name = "Svc_DisplayOrder")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Svc_IsActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>Options for the category dropdown. Filled by the controller, never posted by the browser.</summary>
    [BindNever]
    public List<LookupItemViewModel> Categories { get; set; } = new();
}