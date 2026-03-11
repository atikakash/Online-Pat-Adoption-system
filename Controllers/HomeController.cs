using Microsoft.AspNetCore.Mvc;
using OnlinePetAdoption.Services;

namespace OnlinePetAdoption.Controllers;

public class HomeController : Controller
{
    private readonly IPetService _petService;

    public HomeController(IPetService petService)
    {
        _petService = petService;
    }

    public async Task<IActionResult> Index()
    {
        var pets = await _petService.GetAvailablePetsAsync();
        var categories = await _petService.GetAllCategoriesAsync();
        
        ViewBag.Categories = categories;
        return View(pets.Take(8));
    }

    public async Task<IActionResult> Search(string? search, int? categoryId, string? breed, int? maxAge, string? location)
    {
        var pets = await _petService.SearchPetsAsync(search, categoryId, breed, maxAge, location);
        var categories = await _petService.GetAllCategoriesAsync();
        
        ViewBag.Categories = categories;
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Breed = breed;
        ViewBag.MaxAge = maxAge;
        ViewBag.Location = location;
        
        return View("Index", pets);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
