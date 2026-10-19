using DentaCare.Web.Constants;
using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.Specializations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DentaCare.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Policies.AdminOnly)]
public class SpecializationsController : Controller
{
    private const int PageSize = 10;

    private readonly ISpecializationService _service;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public SpecializationsController(ISpecializationService service, IStringLocalizer<SharedResource> localizer)
    {
        _service = service;
        _localizer = localizer;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _service.GetPagedAsync(search, page, PageSize);
        return View(new SpecializationIndexViewModel { Search = search, Result = result });
    }

    [HttpGet]
    public IActionResult Create() => View(new SpecializationFormViewModel { DisplayOrder = 100 });

    [HttpPost]
    public async Task<IActionResult> Create(SpecializationFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _service.CreateAsync(model);
        if (!result.Succeeded)
        {
            AddServiceError(result.ErrorCode);
            return View(model);
        }

        TempData["Success"] = _localizer["Spec_Created"].Value;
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
    public async Task<IActionResult> Edit(int id, SpecializationFormViewModel model)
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

            AddServiceError(result.ErrorCode);
            return View(model);
        }

        TempData["Success"] = _localizer["Spec_Updated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result.Succeeded)
            return NotFound();

        TempData["Success"] = _localizer["Spec_Deleted"].Value;
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Turns a service error code into a friendly message shown next to the Slug field.</summary>
    private void AddServiceError(string? code)
    {
        var key = code == "slug_taken" ? "Spec_SlugTaken" : "Spec_SlugInvalid";
        ModelState.AddModelError(nameof(SpecializationFormViewModel.Slug), _localizer[key]);
    }
}