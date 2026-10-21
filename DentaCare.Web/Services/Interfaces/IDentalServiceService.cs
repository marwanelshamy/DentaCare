using DentaCare.Web.Models.Common;
using DentaCare.Web.ViewModels.Admin.DentalServices;
using DentaCare.Web.ViewModels.Shared;

namespace DentaCare.Web.Services.Interfaces;

public interface IDentalServiceService
{
    Task<PagedResult<DentalServiceListItemViewModel>> GetPagedAsync(
        string? search, int? categoryId, int pageNumber, int pageSize);

    /// <summary>Returns null when the id does not exist.</summary>
    Task<DentalServiceFormViewModel?> GetForEditAsync(int id);

    /// <summary>Active categories for a dropdown, ordered by DisplayOrder.</summary>
    Task<List<LookupItemViewModel>> GetCategoryOptionsAsync();

    /// <summary>Error codes on failure: "category_invalid", "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult<int>> CreateAsync(DentalServiceFormViewModel model);

    /// <summary>Error codes on failure: "not_found", "category_invalid", "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult> UpdateAsync(DentalServiceFormViewModel model);

    /// <summary>Soft delete. Error code on failure: "not_found".</summary>
    Task<ServiceResult> DeleteAsync(int id);
}