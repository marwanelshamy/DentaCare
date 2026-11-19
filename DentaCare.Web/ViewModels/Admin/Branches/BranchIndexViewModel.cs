using DentaCare.Web.Models.Common;

namespace DentaCare.Web.ViewModels.Admin.Branches;

public class BranchIndexViewModel
{
    public PagedResult<BranchListItemViewModel> Result { get; set; } = null!;
    public string? Search { get; set; }
}