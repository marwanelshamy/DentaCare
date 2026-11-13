using DentaCare.Web.Constants;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.DentalServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DentaCare.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Policies.AdminOnly)]
public class DentalServicesController : Controller
{
    private const int PageSize = 10;

    private readonly IDentalServiceService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public DentalServicesController(IDentalServiceService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
    {
        var result = await _service.GetPagedAsync(search, categoryId, page, PageSize);
        var categories = await _service.GetCategoryOptionsAsync();

        return View(new DentalServiceIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Categories = categories,
            Result = result
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new DentalServiceFormViewModel { DisplayOrder = 100 };
        model.Categories = await _service.GetCategoryOptionsAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DentalServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _service.GetCategoryOptionsAsync();
            return View(model);
        }

        var result = await _service.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceError(result.ErrorCode);
            model.Categories = await _service.GetCategoryOptionsAsync();
            return View(model);
        }

        TempData["Success"] = _localizer["Svc_Created"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetForEditAsync(id);
        if (model is null)
            return NotFound();

        model.Categories = await _service.GetCategoryOptionsAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, DentalServiceFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            model.Categories = await _service.GetCategoryOptionsAsync();
            return View(model);
        }

        var result = await _service.UpdateAsync(model);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "not_found")
                return NotFound();

            AddServiceError(result.ErrorCode);
            model.Categories = await _service.GetCategoryOptionsAsync();
            return View(model);
        }

        TempData["Success"] = _localizer["Svc_Updated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result.Succeeded)
            return NotFound();

        TempData["Success"] = _localizer["Svc_Deleted"].Value;
        return RedirectToAction(nameof(Index));
    }

    private void AddServiceError(string? code)
    {
        if (code == "category_invalid")
        {
            ModelState.AddModelError(nameof(DentalServiceFormViewModel.CategoryId), _localizer["Svc_CategoryInvalid"]);
            return;
        }

        var key = code == "slug_taken" ? "Svc_SlugTaken" : "Svc_SlugInvalid";
        ModelState.AddModelError(nameof(DentalServiceFormViewModel.Slug), _localizer[key]);
    }
}