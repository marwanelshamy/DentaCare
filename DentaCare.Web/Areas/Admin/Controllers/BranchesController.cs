using DentaCare.Web.Services.Interfaces;
using DentaCare.Web.ViewModels.Admin.Branches;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentaCare.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = "AdminOnly")] // ADAPT: use the same policy as your other Admin controllers
public class BranchesController : Controller
{
    private const int PageSize = 10;

    private readonly IBranchService _service;

    public BranchesController(IBranchService service) => _service = service;

    // GET: /Admin/Branches?search=...&page=2
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        if (page < 1) page = 1;

        ViewBag.Search = search; // keeps the search box filled after submit
        var result = await _service.GetPagedAsync(search, page, PageSize);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", _service.GetNewForm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BranchFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _service.CreateAsync(model);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not create the branch.");
            return View("Form", model);
        }

        TempData["Success"] = "Branch created."; // ADAPT: match your TempData key / localized text
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _service.GetForEditAsync(id);
        if (model is null) return NotFound();

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BranchFormViewModel model)
    {
        // The URL id is the source of truth; never trust an Id posted in the form body.
        model.Id = id;

        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _service.UpdateAsync(model);

        if (!result.Succeeded)
        {
            if (result.ErrorCode == "not_found") return NotFound();

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Could not update the branch.");
            return View("Form", model);
        }

        TempData["Success"] = "Branch updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (result.Succeeded)
            TempData["Success"] = "Branch deleted.";
        else
            TempData["Error"] = result.ErrorMessage ?? "Could not delete the branch.";

        return RedirectToAction(nameof(Index));
    }
}