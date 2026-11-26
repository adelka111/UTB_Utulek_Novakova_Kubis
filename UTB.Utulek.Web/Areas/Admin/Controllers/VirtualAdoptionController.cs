using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Domain.Enums;

namespace UTB.Utulek.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
public class VirtualAdoptionController : Controller
{
    private readonly IVirtualAdoptionAppService _adoptionAppService;

    public VirtualAdoptionController(IVirtualAdoptionAppService adoptionAppService)
    {
        _adoptionAppService = adoptionAppService;
    }

    public IActionResult Index()
    {
        IList<VirtualAdoption> adoptions = _adoptionAppService.SelectAll();
        return View(adoptions);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        VirtualAdoption? adoption = _adoptionAppService.GetById(id);
        if (adoption == null)
        {
            return NotFound();
        }

        VirtualAdoptionEditViewModel model = new VirtualAdoptionEditViewModel
        {
            Id = adoption.Id,
            MonthlyAmount = (int)Math.Round(adoption.MonthlyAmount),
            Message = adoption.Message,
            IsActive = adoption.IsActive
        };
        FillDisplayFields(model, adoption);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, VirtualAdoptionEditViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        VirtualAdoption? adoption = _adoptionAppService.GetById(id);
        if (adoption == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            // Zvíře, uživatel a datum se berou z databáze, ne z formuláře.
            FillDisplayFields(model, adoption);
            return View(model);
        }

        if (!_adoptionAppService.Edit(model))
        {
            return NotFound();
        }

        TempData["Success"] = "Adopce byla upravena.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int id)
    {
        if (!_adoptionAppService.Cancel(id))
        {
            return NotFound();
        }

        TempData["Success"] = "Adopce byla zrušena.";
        return RedirectToAction(nameof(Index));
    }

    private static void FillDisplayFields(VirtualAdoptionEditViewModel model, VirtualAdoption adoption)
    {
        model.AnimalName = adoption.Animal?.Name;
        model.UserName = adoption.User?.FullName ?? adoption.User?.Email;
        model.StartDate = adoption.StartDate;
    }
}
