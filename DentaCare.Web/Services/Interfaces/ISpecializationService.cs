using DentaCare.Web.Models.Common;
using DentaCare.Web.ViewModels.Admin.Specializations;

namespace DentaCare.Web.Services.Interfaces;

public interface ISpecializationService
{
    Task<PagedResult<SpecializationListItemViewModel>> GetPagedAsync(string? search, int pageNumber, int pageSize);

    /// <summary>Returns null when the id does not exist (the controller answers NotFound).</summary>
    Task<SpecializationFormViewModel?> GetForEditAsync(int id);

    /// <summary>Error codes on failure: "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult<int>> CreateAsync(SpecializationFormViewModel model);

    /// <summary>Error codes on failure: "not_found", "slug_invalid", "slug_taken".</summary>
    Task<ServiceResult> UpdateAsync(SpecializationFormViewModel model);

    /// <summary>Soft delete. Error code on failure: "not_found".</summary>
    Task<ServiceResult> DeleteAsync(int id);
}