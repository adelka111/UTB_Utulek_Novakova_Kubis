using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Utulek.Application.Abstraction;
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
}
