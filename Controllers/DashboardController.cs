using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Data;
using OnlinePetAdoption.Models.ViewModels;
using System.Security.Claims;

namespace OnlinePetAdoption.Controllers;

public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var model = new DashboardViewModel();

        if (User.IsInRole("Admin"))
        {
            model.TotalPets = await _context.Pets.CountAsync();
            model.AvailablePets = await _context.Pets.CountAsync(p => p.Status == "Available");
            model.AdoptedPets = await _context.Pets.CountAsync(p => p.Status == "Adopted");
            model.TotalUsers = await _context.Users.CountAsync();
            model.TotalRequests = await _context.AdoptionRequests.CountAsync();
            model.PendingRequests = await _context.AdoptionRequests.CountAsync(r => r.Status == "Pending");
            model.ApprovedRequests = await _context.AdoptionRequests.CountAsync(r => r.Status == "Approved");
        }
        else if (User.IsInRole("Shelter"))
        {
            model.MyPets = await _context.Pets.CountAsync(p => p.OwnerId == userId);
            model.TotalRequests = await _context.AdoptionRequests
                .Include(r => r.Pet)
                .Where(r => r.Pet!.OwnerId == userId)
                .CountAsync();
            model.PendingRequests = await _context.AdoptionRequests
                .Include(r => r.Pet)
                .Where(r => r.Pet!.OwnerId == userId && r.Status == "Pending")
                .CountAsync();
            model.ApprovedRequests = await _context.AdoptionRequests
                .Include(r => r.Pet)
                .Where(r => r.Pet!.OwnerId == userId && r.Status == "Approved")
                .CountAsync();
        }
        else
        {
            model.MyRequests = await _context.AdoptionRequests
                .CountAsync(r => r.UserId == userId);
        }

        return View(model);
    }
}
