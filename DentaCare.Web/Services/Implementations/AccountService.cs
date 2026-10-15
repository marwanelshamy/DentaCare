using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using DentaCare.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace DentaCare.Web.Services.Implementations;

public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signIn,
        ILogger<AccountService> logger)
    {
        _users = users;
        _signIn = signIn;
        _logger = logger;
    }

    public async Task<ServiceResult<LoginSuccess>> LoginAsync(string email, string password, bool rememberMe)
    {
        var user = await _users.FindByEmailAsync(email.Trim());
        if (user is null)
            return ServiceResult<LoginSuccess>.Failure("invalid", "Incorrect email or password.");

        // Verifies the password AND counts failed attempts toward lockout
        var check = await _signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

        if (check.IsLockedOut)
        {
            _logger.LogWarning("Login blocked, account locked out: {UserId}", user.Id);
            return ServiceResult<LoginSuccess>.Failure("locked", "Account locked.");
        }

        if (!check.Succeeded)
            return ServiceResult<LoginSuccess>.Failure("invalid", "Incorrect email or password.");

        // Checked only AFTER the password is correct, so strangers cannot discover disabled accounts
        if (!user.IsActive)
            return ServiceResult<LoginSuccess>.Failure("inactive", "Account disabled.");

        await _signIn.SignInAsync(user, isPersistent: rememberMe);

        var roles = (await _users.GetRolesAsync(user)).ToList();
        _logger.LogInformation("User logged in: {UserId}", user.Id);

        return ServiceResult<LoginSuccess>.Success(new LoginSuccess(roles));
    }

    public Task LogoutAsync() => _signIn.SignOutAsync();
}