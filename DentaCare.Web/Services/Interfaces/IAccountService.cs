using DentaCare.Web.Models.Common;

namespace DentaCare.Web.Services.Interfaces;

public record LoginSuccess(IReadOnlyList<string> Roles);

public interface IAccountService
{
    /// <summary>Error codes on failure: "invalid", "locked", "inactive".</summary>
    Task<ServiceResult<LoginSuccess>> LoginAsync(string email, string password, bool rememberMe);

    Task LogoutAsync();
}