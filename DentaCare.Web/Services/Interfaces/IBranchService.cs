using DentaCare.Web.Models.Common;
using DentaCare.Web.ViewModels.Admin.Branches;

namespace DentaCare.Web.Services.Interfaces;

public interface IBranchService
{
    Task<PagedResult<BranchListItemViewModel>> GetPagedAsync(string? search, int page, int pageSize);

    // Empty form with all 7 weekdays prefilled (used by Create GET).
    BranchFormViewModel GetNewForm();

    // Returns null if the branch doesn't exist (or is soft-deleted).
    Task<BranchFormViewModel?> GetForEditAsync(int id);

    Task<ServiceResult<int>> CreateAsync(BranchFormViewModel model);
    Task<ServiceResult> UpdateAsync(BranchFormViewModel model);
    Task<ServiceResult> DeleteAsync(int id);
}