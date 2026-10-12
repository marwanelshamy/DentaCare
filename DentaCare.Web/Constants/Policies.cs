namespace DentaCare.Web.Constants;

/// <summary>Named authorization policies (registered in Program.cs).</summary>
public static class Policies
{
    public const string StaffOnly = "StaffOnly";      // Admin, Receptionist, SuperAdmin
    public const string AdminOnly = "AdminOnly";      // Admin, SuperAdmin
    public const string DoctorOnly = "DoctorOnly";    // Doctor
    public const string PatientOnly = "PatientOnly";  // Patient
}
