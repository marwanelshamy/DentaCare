using Microsoft.AspNetCore.Identity;

namespace DentaCare.Web.Models.Entities;

/// <summary>
/// The login account. Extends IdentityUser (which already has Email, PhoneNumber, PasswordHash, etc.).
/// Doctors, patients, receptionists and admins all have one ApplicationUser.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    /// <summary>"ar" or "en". Used for emails and the UI language after login.</summary>
    public string PreferredLanguage { get; set; } = "ar";

    public string? ProfileImagePath { get; set; }

    /// <summary>Deactivated users cannot log in, but their history is kept.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}