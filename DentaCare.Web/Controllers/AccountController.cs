using System.Security.Claims;
using DentaCare.Web.Constants;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
namespace DentaCare.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accounts;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AccountController(IAccountService accounts, IStringLocalizer<SharedResource> localizer)
    {
        _accounts = accounts;
        _localizer = localizer;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectByRoles(User.FindAll(ClaimTypes.Role).Select(c => c.Value));

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _accounts.LoginAsync(model.Email, model.Password, model.RememberMe);

        if (!result.Succeeded)
        {
            var key = result.ErrorCode switch
            {
                "locked" => "Login_Locked",
                "inactive" => "Login_Inactive",
                _ => "Login_Invalid"
            };
            ModelState.AddModelError(string.Empty, _localizer[key]);
            model.Password = string.Empty;
            return View(model);
        }

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        return RedirectByRoles(result.Data!.Roles);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _accounts.LogoutAsync();
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme); // makes sure the login cookie is removed
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpGet]
    [Authorize]
    public IActionResult GoToDashboard() =>
        RedirectByRoles(User.FindAll(ClaimTypes.Role).Select(c => c.Value));

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectByRoles(IEnumerable<string> roles)
    {
        var list = roles.ToList();

        if (list.Any(r => r is Roles.SuperAdmin or Roles.Admin or Roles.Receptionist))
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        if (list.Contains(Roles.Doctor))
            return RedirectToAction("Index", "Dashboard", new { area = "Doctor" });

        if (list.Contains(Roles.Patient))
            return RedirectToAction("Index", "Dashboard", new { area = "Patient" });

        return RedirectToAction("Index", "Home", new { area = "" });
    }
}