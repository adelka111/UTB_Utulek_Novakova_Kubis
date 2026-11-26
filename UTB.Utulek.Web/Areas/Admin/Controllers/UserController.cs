using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Enums;
using UTB.Utulek.Domain.Interfaces;

namespace UTB.Utulek.Web.Areas.Admin.Controllers;

// Správa uživatelů jen pro Admina, Manager sem přístup nemá.
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class UserController : Controller
{
    private readonly IUserAppService _userAppService;
    private readonly ICurrentUserService _currentUserService;

    public UserController(IUserAppService userAppService, ICurrentUserService currentUserService)
    {
        _userAppService = userAppService;
        _currentUserService = currentUserService;
    }

    public async Task<IActionResult> Index()
    {
        IList<UserEditViewModel> users = await _userAppService.SelectAll();
        return View(users);
    }

    public async Task<IActionResult> Details(string id)
    {
        UserEditViewModel? user = await _userAppService.GetById(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        UserEditViewModel? user = await _userAppService.GetById(id);
        if (user == null)
        {
            return NotFound();
        }

        await SetIsCurrentUser(id);
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserEditViewModel model)
    {
        if (id != model.Id || await _userAppService.GetById(id) == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            IApplicationUser? currentUser = await _currentUserService.GetCurrentUser(User);
            if (currentUser == null)
            {
                return Challenge();
            }

            string[]? errors = await _userAppService.Edit(model, currentUser.Id);
            if (errors == null || errors.Length == 0)
            {
                TempData["Success"] = "Uživatel byl upraven.";
                return RedirectToAction(nameof(Details), new { id });
            }

            foreach (string error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
        }

        await SetIsCurrentUser(id);
        return View(model);
    }

    // Ve formuláři se u vlastního účtu zobrazí upozornění k roli Admin.
    private async Task SetIsCurrentUser(string id)
    {
        IApplicationUser? currentUser = await _currentUserService.GetCurrentUser(User);
        ViewBag.IsCurrentUser = currentUser != null && currentUser.Id == id;
    }
}
