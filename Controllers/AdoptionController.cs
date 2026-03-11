using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Data;
using OnlinePetAdoption.Models;
using OnlinePetAdoption.Models.ViewModels;
using OnlinePetAdoption.Services;
using System.Security.Claims;

namespace OnlinePetAdoption.Controllers;

public class AdoptionController : Controller
{
    private readonly IPetService _petService;
    private readonly ApplicationDbContext _context;

    public AdoptionController(IPetService petService, ApplicationDbContext context)
    {
        _petService = petService;
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Apply(int petId)
    {
        var pet = await _petService.GetPetByIdAsync(petId);
        if (pet == null)
            return NotFound();

        var model = new AdoptionRequestViewModel
        {
            PetId = petId,
            PetName = pet.PetName,
            PetImage = pet.ImagePath
        };

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(AdoptionRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var pet = await _petService.GetPetByIdAsync(model.PetId);
            if (pet != null)
            {
                model.PetName = pet.PetName;
                model.PetImage = pet.ImagePath;
            }
            return View(model);
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var existingRequest = await _context.AdoptionRequests
            .FirstOrDefaultAsync(r => r.PetId == model.PetId && r.UserId == userId && r.Status == "Pending");
        
        if (existingRequest != null)
        {
            TempData["Error"] = "You already have a pending adoption request for this pet.";
            return RedirectToAction("Details", "Pets", new { id = model.PetId });
        }

        var request = new AdoptionRequest
        {
            PetId = model.PetId,
            UserId = userId,
            FullName = model.FullName,
            Address = model.Address,
            Phone = model.Phone,
            LivingSituation = model.LivingSituation,
            HasPreviousPetExperience = model.HasPreviousPetExperience,
            ReasonForAdoption = model.ReasonForAdoption,
            Status = "Pending",
            RequestDate = DateTime.Now
        };

        _context.AdoptionRequests.Add(request);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your adoption request has been submitted!";
        return RedirectToAction("MyRequests");
    }

    [Authorize]
    public async Task<IActionResult> MyRequests()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var requests = await _context.AdoptionRequests
            .Include(r => r.Pet)
                .ThenInclude(p => p!.Category)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.RequestDate)
            .ToListAsync();

        return View(requests);
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Requests()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        IQueryable<AdoptionRequest> query;
        
        if (User.IsInRole("Admin"))
        {
            query = _context.AdoptionRequests
                .Include(r => r.Pet)
                    .ThenInclude(p => p!.Category)
                .Include(r => r.User)
                .OrderByDescending(r => r.RequestDate);
        }
        else
        {
            query = _context.AdoptionRequests
                .Include(r => r.Pet)
                    .ThenInclude(p => p!.Category)
                .Include(r => r.User)
                .Where(r => r.Pet!.OwnerId == userId)
                .OrderByDescending(r => r.RequestDate);
        }

        var requests = await query.ToListAsync();
        return View(requests);
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _context.AdoptionRequests
            .Include(r => r.Pet)
            .FirstOrDefaultAsync(r => r.RequestId == id);

        if (request == null)
            return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (request.Pet!.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        request.Status = "Approved";
        request.ResponseDate = DateTime.Now;
        
        request.Pet.Status = "Adopted";
        
        await _context.SaveChangesAsync();

        TempData["Success"] = "Adoption request approved!";
        return RedirectToAction(nameof(Requests));
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Reject(int id)
    {
        var request = await _context.AdoptionRequests
            .Include(r => r.Pet)
            .FirstOrDefaultAsync(r => r.RequestId == id);

        if (request == null)
            return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (request.Pet!.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();

        request.Status = "Rejected";
        request.ResponseDate = DateTime.Now;
        
        await _context.SaveChangesAsync();

        TempData["Success"] = "Adoption request rejected.";
        return RedirectToAction(nameof(Requests));
    }

    [Authorize(Roles = "Admin,Shelter")]
    public async Task<IActionResult> Details(int id)
    {
        var request = await _context.AdoptionRequests
            .Include(r => r.Pet)
                .ThenInclude(p => p!.Category)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.RequestId == id);

        if (request == null)
            return NotFound();

        return View(request);
    }
}
