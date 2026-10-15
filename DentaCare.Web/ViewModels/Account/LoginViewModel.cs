using System.ComponentModel.DataAnnotations;

namespace DentaCare.Web.ViewModels.Account;

public class LoginViewModel
{
    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_Email")]
    [Display(Name = "Login_Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    [Display(Name = "Login_Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Login_RememberMe")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}