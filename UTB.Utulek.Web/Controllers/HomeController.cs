using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.ViewModels;
using UTB.Utulek.Domain.Entities;
using UTB.Utulek.Web.Models;

namespace UTB.Utulek.Web.Controllers;

public class HomeController : Controller
{
    IAnimalAppService _animalAppService;
    IAnimalUpdateAppService _animalUpdateAppService;
    public HomeController(IAnimalAppService animalAppService, IAnimalUpdateAppService animalUpdateAppService)
    {
        _animalAppService = animalAppService;
        _animalUpdateAppService = animalUpdateAppService;
    }

    public IActionResult Index()
    {
        IList<Animal> animals = _animalAppService.SelectAll();
        return View(animals);
    }

    // Veřejný detail zvířete s jeho novinkami.
    public IActionResult Detail(int id)
    {
        Animal? animal = _animalAppService.GetById(id);
        if (animal == null)
        {
            return NotFound();
        }

        AnimalDetailViewModel model = new AnimalDetailViewModel
        {
            Animal = animal,
            Updates = _animalUpdateAppService.SelectForAnimal(id)
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
