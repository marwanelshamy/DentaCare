using DentaCare.Web.Data;
using DentaCare.Web.Helpers;
using DentaCare.Web.Mapping;
using DentaCare.Web.Models.Common;
using DentaCare.Web.Models.Entities;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.ServiceCategories;
using Microsoft.EntityFrameworkCore;

namespace DentaCare.Web.Services.Implementations;

public class ServiceCategoryService : IServiceCategoryService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ServiceCategoryService> _logger;

    public ServiceCategoryService(AppDbContext db, ILogger<ServiceCategoryService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PagedResult<ServiceCategoryListItemViewModel>> GetPagedAsync(
        string? search, int pageNumber, int pageSize)
    {
        var query = _db.ServiceCategories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.NameEn.Contains(term) || c.NameAr.Contains(term) || c.Slug.Contains(term));
        }

        // c.Services.Count() becomes a SQL COUNT subquery. The soft-delete filter also hides deleted services.
        var projected = query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.NameEn)
            .Select(c => new ServiceCategoryListItemViewModel
            {
                Id = c.Id,
                NameEn = c.NameEn,
                NameAr = c.NameAr,
                Slug = c.Slug,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
                ServicesCount = c.Services.Count()
            });

        return await PagedResult<ServiceCategoryListItemViewModel>.CreateAsync(projected, pageNumber, pageSize);
    }

    public async Task<ServiceCategoryFormViewModel?> GetForEditAsync(int id)
    {
        var entity = await _db.ServiceCategories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return entity?.ToFormViewModel();
    }

    public async Task<ServiceResult<int>> CreateAsync(ServiceCategoryFormViewModel model)
    {
        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult<int>.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        if (await _db.ServiceCategories.AnyAsync(c => c.Slug == slug))
            return ServiceResult<int>.Failure("slug_taken", "This slug is already used.");

        var entity = new ServiceCategory();
        entity.ApplyFrom(model, slug);

        _db.ServiceCategories.Add(entity);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Service category created: {Id} {Slug}", entity.Id, entity.Slug);
        return ServiceResult<int>.Success(entity.Id);
    }

    public async Task<ServiceResult> UpdateAsync(ServiceCategoryFormViewModel model)
    {
        var entity = await _db.ServiceCategories.FirstOrDefaultAsync(c => c.Id == model.Id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Category not found.");

        var slug = ResolveSlug(model);
        if (slug is null)
            return ServiceResult.Failure("slug_invalid", "Could not build a slug. Enter one manually.");

        if (await _db.ServiceCategories.AnyAsync(c => c.Slug == slug && c.Id != model.Id))
            return ServiceResult.Failure("slug_taken", "This slug is already used.");

        entity.ApplyFrom(model, slug);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Service category updated: {Id}", entity.Id);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await _db.ServiceCategories.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null)
            return ServiceResult.Failure("not_found", "Category not found.");

        // Business rule: a category that still has services cannot be deleted.
        // (Deleted services are hidden by the soft-delete filter, so they do not block.)
        var hasServices = await _db.DentalServices.AnyAsync(s => s.CategoryId == id);
        if (hasServices)
            return ServiceResult.Failure("has_services", "This category still contains services.");

        _db.ServiceCategories.Remove(entity); // AppDbContext turns this into a soft delete
        await _db.SaveChangesAsync();

        _logger.LogInformation("Service category deleted (soft): {Id}", id);
        return ServiceResult.Success();
    }

    private static string? ResolveSlug(ServiceCategoryFormViewModel model)
    {
        var slug = string.IsNullOrWhiteSpace(model.Slug)
            ? SlugHelper.Generate(model.NameEn)
            : SlugHelper.Generate(model.Slug);

        return string.IsNullOrEmpty(slug) ? null : slug;
    }
}