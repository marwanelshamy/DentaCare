namespace DentaCare.Web.ViewModels.Admin.Branches;

// Read-only shape for the index table. Only the columns the list needs.
public class BranchListItemViewModel
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}