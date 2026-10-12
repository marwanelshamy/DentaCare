namespace DentaCare.Web.Constants;

/// <summary>Role names used in [Authorize(Roles = ...)] and seeding. One place, no magic strings.</summary>
public static class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Doctor = "Doctor";
    public const string Patient = "Patient";

    public const string Staff = Admin + "," + Receptionist;

    public static readonly string[] All = { SuperAdmin, Admin, Receptionist, Doctor, Patient };
}
