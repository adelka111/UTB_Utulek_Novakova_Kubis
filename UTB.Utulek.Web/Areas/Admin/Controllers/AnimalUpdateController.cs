using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Domain.Enums;

namespace UTB.Utulek.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin) + "," + nameof(UserRole.Manager))]
public class AnimalUpdateController : Controller
{
    private readonly IAnimalUpdateAppService _updateAppService;
    private readonly IAnimalAppService _animalAppService;

    public AnimalUpdateController(IAnimalUpdateAppService updateAppService, IAnimalAppService animalAppService)
    {
        _updateAppService = updateAppService;
        _animalAppService = animalAppService;
    }

    public IActionResult Index()
    {
        IList<AnimalUpdate> updates = _updateAppService.SelectAll();
        return View(updates);
    }

    // animalId je nepovinné, předvybere zvíře ve formuláři.
    [HttpGet]
    public IActionResult Create(int? animalId)
    {
        LoadAnimals();
        return View(new AnimalUpdateViewModel { AnimalId = animalId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AnimalUpdateViewModel model)
    {
        ValidateAnimal(model);

        if (ModelState.IsValid && _updateAppService.Create(model))
        {
            TempData["Success"] = "Novinka byla přidána.";
            return RedirectToAction(nameof(Index));
        }

        LoadAnimals();
        return View(model);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        AnimalUpdate? update = _updateAppService.GetById(id);
        if (update == null)
        {
            return NotFound();
        }

        AnimalUpdateViewModel model = new AnimalUpdateViewModel
        {
            Id = update.Id,
            AnimalId = update.AnimalId,
            Title = update.Title,
            Text = update.Text
        };

        LoadAnimals();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, AnimalUpdateViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        ValidateAnimal(model);

        if (ModelState.IsValid)
        {
            if (!_updateAppService.Edit(model))
            {
                return NotFound();
            }
            TempData["Success"] = "Novinka byla upravena.";
            return RedirectToAction(nameof(Index));
        }

        LoadAnimals();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!_updateAppService.Delete(id))
        {
            return NotFound();
        }

        TempData["Success"] = "Novinka byla smazána.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateAnimal(AnimalUpdateViewModel model)
    {
        // Range na AnimalId hlídá jen nevybrané zvíře; tady se ověří, že zvíře opravdu existuje.
        if (model.AnimalId > 0 && _animalAppService.GetById(model.AnimalId) == null)
        {
            ModelState.AddModelError(nameof(AnimalUpdateViewModel.AnimalId), "Vybrané zvíře neexistuje.");
        }
    }

    private void LoadAnimals()
    {
        ViewBag.Animals = _animalAppService.SelectAll()
            .OrderBy(a => a.Name)
            .Select(a => new SelectListItem(a.Name, a.Id.ToString()))
            .ToList();
    }
}
