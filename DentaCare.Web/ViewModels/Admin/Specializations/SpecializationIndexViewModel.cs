using DentaCare.Web.Models.Common;

namespace DentaCare.Web.ViewModels.Admin.Specializations;

public class SpecializationIndexViewModel
{
    public string? Search { get; set; }
    public PagedResult<SpecializationListItemViewModel> Result { get; set; } = null!;
}