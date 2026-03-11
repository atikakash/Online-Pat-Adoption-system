using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Data;
using OnlinePetAdoption.Models;
using OnlinePetAdoption.Models.ViewModels;
using OnlinePetAdoption.Services;

namespace OnlinePetAdoption.Controllers;

public class PetsController : Controller
{
    private readonly IPetService _petService;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PetsController(IPetService petService, ApplicationDbContext context, IWebHostEnvironment env)
    {
        _petService = petService;
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        IEnumerable<Pet> pets;
        
        if (!string.IsNullOrEmpty(search))
        {
            pets = await _petService.SearchPetsAsync(search, categoryId, null, null, null);
        }
        else if (categoryId.HasValue)
        {
            pets = await _petService.SearchPetsAsync(null, categoryId, null, null, null);
        }
        else
        {
            pets = await _petService.GetAvailablePetsAsync();
        }

        var categories = await _petService.GetAllCategoriesAsync();
        ViewBag.Categories = categories;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.Search = search;
        
        return View(pets);
    }

    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet == null)
            return NotFound();

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                ViewBag.IsFavorite = await _petService.IsFavoriteAsync(userId, id);
            }
        }

        return View(pet);
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> MyPets()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return NotFound();

        var pets = await _petService.GetPetsByOwnerAsync(userId);
        return View(pets);
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Create()
    {
        var categories = await _petService.GetAllCategoriesAsync();
        var model = new PetViewModel
        {
            Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "CategoryId", "CategoryName")
        };
        return View(model);
    }

    [Authorize(Roles = "Admin,Shelter")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PetViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _petService.GetAllCategoriesAsync();
            model.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "CategoryId", "CategoryName");
            return View(model);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        var pet = new Pet
        {
            PetName = model.PetName,
            CategoryId = model.CategoryId,
            Breed = model.Breed,
            Age = model.Age,
            Gender = model.Gender,
            Description = model.Description,
            VaccinationStatus = model.VaccinationStatus,
            Location = model.Location,
            OwnerId = userId,
            Status = "Available"
        };

        if (model.Image != null && model.Image.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
            var filePath = Path.Combine(_env.WebRootPath, "images", "pets", fileName);
            
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.Image.CopyToAsync(stream);
            }
            
            pet.ImagePath = "/images/pets/" + fileName;
        }

        await _petService.AddPetAsync(pet);
        
        TempData["Success"] = "Pet added successfully!";
        return RedirectToAction(nameof(MyPets));
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet == null)
            return NotFound();

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (pet.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        var categories = await _petService.GetAllCategoriesAsync();
        
        var model = new PetViewModel
        {
            PetId = pet.PetId,
            PetName = pet.PetName,
            CategoryId = pet.CategoryId,
            Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "CategoryId", "CategoryName"),
            Breed = pet.Breed,
            Age = pet.Age,
            Gender = pet.Gender,
            Description = pet.Description,
            ExistingImagePath = pet.ImagePath,
            VaccinationStatus = pet.VaccinationStatus,
            Location = pet.Location,
            Status = pet.Status
        };
        
        return View(model);
    }

    [Authorize(Roles = "Admin,Shelter")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PetViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _petService.GetAllCategoriesAsync();
            model.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "CategoryId", "CategoryName");
            return View(model);
        }

        var pet = await _petService.GetPetByIdAsync(model.PetId);
        if (pet == null)
            return NotFound();

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (pet.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        pet.PetName = model.PetName;
        pet.CategoryId = model.CategoryId;
        pet.Breed = model.Breed;
        pet.Age = model.Age;
        pet.Gender = model.Gender;
        pet.Description = model.Description;
        pet.VaccinationStatus = model.VaccinationStatus;
        pet.Location = model.Location;
        pet.Status = model.Status;

        if (model.Image != null && model.Image.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image.FileName);
            var filePath = Path.Combine(_env.WebRootPath, "images", "pets", fileName);
            
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.Image.CopyToAsync(stream);
            }
            
            pet.ImagePath = "/images/pets/" + fileName;
        }

        await _petService.UpdatePetAsync(pet);
        
        TempData["Success"] = "Pet updated successfully!";
        return RedirectToAction(nameof(MyPets));
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _petService.GetPetByIdAsync(id);
        if (pet == null)
            return NotFound();

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (pet.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        return View(pet);
    }

    [Authorize(Roles = "Admin,Shelter")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _petService.DeletePetAsync(id);
        TempData["Success"] = "Pet deleted successfully!";
        return RedirectToAction(nameof(MyPets));
    }

    [Authorize]
    public async Task<IActionResult> ToggleFavorite(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var isFavorite = await _petService.IsFavoriteAsync(userId, id);
        
        if (isFavorite)
            await _petService.RemoveFavoriteAsync(userId, id);
        else
            await _petService.AddFavoriteAsync(userId, id);

        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    public async Task<IActionResult> Favorites()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var pets = await _petService.GetFavoritesAsync(userId);
        return View(pets);
    }
}
