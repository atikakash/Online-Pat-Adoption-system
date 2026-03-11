using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Data;
using OnlinePetAdoption.Models;

namespace OnlinePetAdoption.Services;

public class PetService : IPetService
{
    private readonly ApplicationDbContext _context;

    public PetService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pet>> GetAllPetsAsync()
    {
        return await _context.Pets
            .Include(p => p.Category)
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Pet>> GetAvailablePetsAsync()
    {
        return await _context.Pets
            .Include(p => p.Category)
            .Include(p => p.Owner)
            .Where(p => p.Status == "Available")
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Pet?> GetPetByIdAsync(int id)
    {
        return await _context.Pets
            .Include(p => p.Category)
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.PetId == id);
    }

    public async Task<IEnumerable<Pet>> SearchPetsAsync(string? search, int? categoryId, string? breed, int? maxAge, string? location)
    {
        var query = _context.Pets
            .Include(p => p.Category)
            .Include(p => p.Owner)
            .Where(p => p.Status == "Available")
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            query = query.Where(p => p.PetName.ToLower().Contains(search) ||
                (p.Breed != null && p.Breed.ToLower().Contains(search)) ||
                (p.Description != null && p.Description.ToLower().Contains(search)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrEmpty(breed))
        {
            query = query.Where(p => p.Breed != null && p.Breed.ToLower().Contains(breed.ToLower()));
        }

        if (maxAge.HasValue)
        {
            query = query.Where(p => p.Age <= maxAge.Value);
        }

        if (!string.IsNullOrEmpty(location))
        {
            query = query.Where(p => p.Location != null && p.Location.ToLower().Contains(location.ToLower()));
        }

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<Pet> AddPetAsync(Pet pet)
    {
        pet.CreatedAt = DateTime.Now;
        pet.Status = "Available";
        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    public async Task<Pet> UpdatePetAsync(Pet pet)
    {
        _context.Pets.Update(pet);
        await _context.SaveChangesAsync();
        return pet;
    }

    public async Task DeletePetAsync(int id)
    {
        var pet = await _context.Pets.FindAsync(id);
        if (pet != null)
        {
            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<IEnumerable<Pet>> GetPetsByOwnerAsync(string ownerId)
    {
        return await _context.Pets
            .Include(p => p.Category)
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> IsFavoriteAsync(string userId, int petId)
    {
        return await _context.Favorites.AnyAsync(f => f.UserId == userId && f.PetId == petId);
    }

    public async Task AddFavoriteAsync(string userId, int petId)
    {
        if (!await IsFavoriteAsync(userId, petId))
        {
            var favorite = new Favorite { UserId = userId, PetId = petId };
            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveFavoriteAsync(string userId, int petId)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PetId == petId);
        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Pet>> GetFavoritesAsync(string userId)
    {
        return await _context.Favorites
            .Include(f => f.Pet)
                .ThenInclude(p => p!.Category)
            .Where(f => f.UserId == userId)
            .Select(f => f.Pet!)
            .ToListAsync();
    }
}
