using DentaCare.Web.Data;
using DentaCare.Web.Helpers;
using DentaCare.Web.Mapping;
using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.Specializations;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Services.Implementations;

public class SpecializationService : ISpecializationService
{
    private readonly AppDbContext _db;
    private readonly ILogger<SpecializationService> _logger;

    public SpecializationService(AppDbContext db, ILogger<SpecializationService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<SpecializationListItemViewModel>> GetPagedAsync(
        string? search, int pageNumber, int pageSize)
    {
        // AsNoTracking: we only read, so EF does not need to track changes (faster)
        var query = _db.Specializations.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.NameEn.Contains(term) || s.NameAr.Contains(term) || s.Slug.Contains(term));
        }

        // Project to the ViewModel INSIDE the query, so SQL selects only the columns we need
        var projected = query
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => new SpecializationListItemViewModel
            {
                Id = s.Id,
                NameEn = s.NameEn,
                NameAr = s.NameAr,
                Slug = s.Slug,
                DisplayOrder = s.DisplayOrder,
                IsActive = s.IsActive
            });

        return await PagedResult<SpecializationListItemViewModel>.CreateAsync(projected, pageNumber, pageSize);
    }

    public async Task<SpecializationFormViewModel?> GetForEditAsync(int id)
    {
        var entity = await _db.Specializations.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return entity?.ToFormViewModel();
    }

    public async Task<ServiceResult<int>> CreateAsync(SpecializationFormViewModel model)
    {
        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult<int>.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        if (await _db.Specializations.AnyAsync(s => s.Slug == slug))
            return ServiceResult<int>.Failure("slug_taken", "This slug is already used.");

        var entity = new Specialization();
        entity.ApplyFrom(model, slug);

        _db.Specializations.Add(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Specialization created: {Id} {Slug}", entity.Id, entity.Slug);
        return ServiceResult<int>.Success(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(SpecializationFormViewModel model)
    {
        var entity = await _db.Specializations.FirstOrDefaultAsync(s => s.Id == model.Id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Specialization not found.");

        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        // Same slug is allowed for the same row, so exclude it from the check
        if (await _db.Specializations.AnyAsync(s => s.Slug == slug && s.Id != model.Id))
            return ServiceResult.Failure("slug_taken", "This slug is already used.");

        entity.ApplyFrom(model, slug);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Specialization updated: {Id}", entity.Id);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await _db.Specializations.FirstOrDefaultAsync(s => s.Id == id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Specialization not found.");

        // AppDbContext turns Remove into a soft delete (IsDeleted = true), so history is kept
        _db.Specializations.Remove(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Specialization deleted (soft): {Id}", id);
        return ServiceResult.Success();
    }

    /// <summary>Uses the typed slug, or builds one from the English name. Returns null if nothing valid results.</summary>
    private static string? ResolveSlug(SpecializationFormViewModel model)
    {
        var slug = string.IsNullOrWhiteSpace(model.Slug)
            ? SlugHelper.Generate(model.NameEn)
            : SlugHelper.Generate(model.Slug);

        return string.IsNullOrEmpty(slug) ? null : slug;
    }
}