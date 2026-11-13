using DentaCare.Web.Data;
using DentaCare.Web.Helpers;
using DentaCare.Web.Mapping;
using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.DentalServices;
using DentaCare.Web.ViewModels.Shared;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Services.Implementations;

public class DentalServiceService : IDentalServiceService
{
    private readonly AppDbContext _db;
    private readonly ILogger<DentalServiceService> _logger;

    public DentalServiceService(AppDbContext db, ILogger<DentalServiceService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<DentalServiceListItemViewModel>> GetPagedAsync(
        string? search, int? categoryId, int pageNumber, int pageSize)
    {
        var query = _db.DentalServices.AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(s => s.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.NameEn.Contains(term) || s.NameAr.Contains(term) || s.Slug.Contains(term));
        }

        var projected = query
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.NameEn)
            .Select(s => new DentalServiceListItemViewModel
            {
                Id = s.Id,
                NameEn = s.NameEn,
                NameAr = s.NameAr,
                CategoryNameEn = s.Category.NameEn,
                CategoryNameAr = s.Category.NameAr,
                Price = s.Price,
                ShowPrice = s.ShowPrice,
                DurationMinutes = s.DurationMinutes,
                IsBookableOnline = s.IsBookableOnline,
                DisplayOrder = s.DisplayOrder,
                IsActive = s.IsActive
            });

        return await PagedResult<DentalServiceListItemViewModel>.CreateAsync(projected, pageNumber, pageSize);
    }

    public async Task<DentalServiceFormViewModel?> GetForEditAsync(int id)
    {
        var entity = await _db.DentalServices.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (entity is null) return null;

        var model = entity.ToFormViewModel();
        model.Categories = await GetCategoryOptionsAsync();
        return model;
    }

    public async Task<List<LookupItemViewModel>> GetCategoryOptionsAsync()
    {
        // The soft-delete filter already hides deleted categories; IsActive further hides paused ones.
        return await _db.ServiceCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new LookupItemViewModel { Id = c.Id, NameEn = c.NameEn, NameAr = c.NameAr })
            .ToListAsync();
    }

    public async Task<ServiceResult<int>> CreateAsync(DentalServiceFormViewModel model)
    {
        if (!await _db.ServiceCategories.AnyAsync(c => c.Id == model.CategoryId))
            return ServiceResult<int>.Failure("category_invalid", "Selected category does not exist.");

        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult<int>.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        if (await _db.DentalServices.AnyAsync(s => s.Slug == slug))
            return ServiceResult<int>.Failure("slug_taken", "This slug is already used.");

        var entity = new DentalService();
        entity.ApplyFrom(model, slug);

        _db.DentalServices.Add(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Dental service created: {Id} {Slug}", entity.Id, entity.Slug);
        return ServiceResult<int>.Success(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(DentalServiceFormViewModel model)
    {
        var entity = await _db.DentalServices.FirstOrDefaultAsync(s => s.Id == model.Id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Service not found.");

        if (!await _db.ServiceCategories.AnyAsync(c => c.Id == model.CategoryId))
            return ServiceResult.Failure("category_invalid", "Selected category does not exist.");

        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        if (await _db.DentalServices.AnyAsync(s => s.Slug == slug && s.Id != model.Id))
            return ServiceResult.Failure("slug_taken", "This slug is already used.");

        entity.ApplyFrom(model, slug);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Dental service updated: {Id}", entity.Id);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await _db.DentalServices.FirstOrDefaultAsync(s => s.Id == id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Service not found.");

        // Phase 4 will add a similar guard here: a service with existing appointments should not be hard-removed.
        // Soft delete already protects history, so nothing extra is needed yet.
        _db.DentalServices.Remove(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Dental service deleted (soft): {Id}", id);
        return ServiceResult.Success();
    }

    private static string? ResolveSlug(DentalServiceFormViewModel model)
    {
        var slug = string.IsNullOrWhiteSpace(model.Slug)
            ? SlugHelper.Generate(model.NameEn)
            : SlugHelper.Generate(model.Slug);

        return string.IsNullOrEmpty(slug) ? null : slug;
    }
}