using DentaCare.Web.Data;
using DentaCare.Web.Mapping;
using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.Branches;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Services.Implementations;

public class BranchService : IBranchService
{
    private readonly AppDbContext _db;

    public BranchService(AppDbContext db) => _db = db;

    public async Task<PagedResult<BranchListItemViewModel>> GetPagedAsync(string? search, int page, int pageSize)
    {
        var query = _db.Branches.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(b =>
                b.NameEn.Contains(term) ||
                b.NameAr.Contains(term) ||
                (b.Phone != null && b.Phone.Contains(term)));
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(b => b.DisplayOrder)
            .ThenBy(b => b.NameEn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // Press F12 on PagedResult to confirm the order is (items, totalCount, page, pageSize).
        return new PagedResult<BranchListItemViewModel>(
            items.Select(b => b.ToListItem()).ToList(),
            total,
            page,
            pageSize);
    }

    public BranchFormViewModel GetNewForm() => new()
    {
        WorkingHours = BranchMapping.DefaultWeek()
    };

    public async Task<BranchFormViewModel?> GetForEditAsync(int id)
    {
        var branch = await _db.Branches
            .AsNoTracking()
            .Include(b => b.WorkingHours)
            .FirstOrDefaultAsync(b => b.Id == id);

        return branch?.ToForm();
    }

    public async Task<ServiceResult<int>> CreateAsync(BranchFormViewModel model)
    {
        var branch = new Branch();
        model.ApplyTo(branch);

        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();

        return ServiceResult<int>.Success(branch.Id);
    }

    public async Task<ServiceResult> UpdateAsync(BranchFormViewModel model)
    {
        var branch = await _db.Branches
            .Include(b => b.WorkingHours)
            .FirstOrDefaultAsync(b => b.Id == model.Id);

        if (branch is null)
            return ServiceResult.Failure("not_found", "Branch not found.");

        model.ApplyTo(branch);
        await _db.SaveChangesAsync();

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var branch = await _db.Branches
            .Include(b => b.WorkingHours)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (branch is null)
            return ServiceResult.Failure("not_found", "Branch not found.");

        // Soft delete doesn't fire a DB cascade, so remove the children explicitly.
        _db.BranchWorkingHours.RemoveRange(branch.WorkingHours);
        _db.Branches.Remove(branch);

        await _db.SaveChangesAsync();
        return ServiceResult.Success();
    }
}