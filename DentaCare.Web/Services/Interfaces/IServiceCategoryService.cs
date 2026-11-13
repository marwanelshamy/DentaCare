using DentaCare.Web.Models.Common;
using DentaCare.Web.ViewModels.Admin.ServiceCategories;

namespace DentaCare.Web.Services.Interfaces;

public interface IServiceCategoryService
{
    Task<PagedResult<ServiceCategoryListItemViewModel>> GetPagedAsync(string? search, int pageNumber, int pageSize);

    /// <summary>Returns null when the id does not exist.</summary>
    Task<ServiceCategoryFormViewModel?> GetForEditAsync(int id);

    /// <summary>Error codes on failure: "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult<int>> CreateAsync(ServiceCategoryFormViewModel model);

    /// <summary>Error codes on failure: "not_found", "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult> UpdateAsync(ServiceCategoryFormViewModel model);

    /// <summary>Soft delete. Error codes on failure: "not_found", "has_services".</summary>
    Task<ServiceResult> DeleteAsync(int id);
}