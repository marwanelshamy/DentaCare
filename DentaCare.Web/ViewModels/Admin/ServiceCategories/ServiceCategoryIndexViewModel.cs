using DentaCare.Web.Models.Common;

namespace DentaCare.Web.ViewModels.Admin.ServiceCategories;

public class ServiceCategoryIndexViewModel
{
    public string? Search { get; set; }
    public PagedResult<ServiceCategoryListItemViewModel> Result { get; set; } = null!;
}