using DentaCare.Web.Models.Common;
using DentaCare.Web.ViewModels.Shared;

namespace DentaCare.Web.ViewModels.Admin.DentalServices;

public class DentalServiceIndexViewModel
{
    public string? Search { get; set; }

    /// <summary>Selected category filter. Null means all categories.</summary>
    public int? CategoryId { get; set; }

    /// <summary>Options for the category filter dropdown.</summary>
    public List<LookupItemViewModel> Categories { get; set; } = new();

    public PagedResult<DentalServiceListItemViewModel> Result { get; set; } = null!;
}