using DentaCare.Web.Constants;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.ServiceCategories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DentaCare.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Policies.AdminOnly)]
public class ServiceCategoriesController : Controller
{
    private const int PageSize = 10;

    private readonly IServiceCategoryService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public ServiceCategoriesController(IServiceCategoryService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _service.GetPagedAsync(search, page, PageSize);
        return View(new ServiceCategoryIndexViewModel { Search = search, Result = result });
    }

    [HttpGet]
    public IActionResult Create() => View(new ServiceCategoryFormViewModel { DisplayOrder = 100 });

    [HttpPost]
    public async Task<IActionResult> Create(ServiceCategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _service.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddSlugError(result.ErrorCode);
            return View(model);
        }

        TempData["Success"] = _localizer["Cat_Created"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetForEditAsync(id);
        if (model is null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ServiceCategoryFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        var result = await _service.UpdateAsync(model);
        if (!result.Succeeded)
        {
            if (result.ErrorCode == "not_found")
                return NotFound();

            AddSlugError(result.ErrorCode);
            return View(model);
        }

        TempData["Success"] = _localizer["Cat_Updated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result.Succeeded)
        {
            // "has_services" is a normal business situation, so we show a message instead of an error page
            if (result.ErrorCode == "has_services")
            {
                TempData["Error"] = _localizer["Cat_HasServices"].Value;
                return RedirectToAction(nameof(Index));
            }

            return NotFound();
        }

        TempData["Success"] = _localizer["Cat_Deleted"].Value;
        return RedirectToAction(nameof(Index));
    }

    private void AddSlugError(string? code)
    {
        var key = code == "slug_taken" ? "Cat_SlugTaken" : "Cat_SlugInvalid";
        ModelState.AddModelError(nameof(ServiceCategoryFormViewModel.Slug), _localizer[key]);
    }
}