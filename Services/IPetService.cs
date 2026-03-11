using OnlinePetAdoption.Models;

namespace OnlinePetAdoption.Services;

public interface IPetService
{
    Task<IEnumerable<Pet>> GetAllPetsAsync();
    Task<IEnumerable<Pet>> GetAvailablePetsAsync();
    Task<Pet?> GetPetByIdAsync(int id);
    Task<IEnumerable<Pet>> SearchPetsAsync(string? search, int? categoryId, string? breed, int? maxAge, string? location);
    Task<Pet> AddPetAsync(Pet pet);
    Task<Pet> UpdatePetAsync(Pet pet);
    Task DeletePetAsync(int id);
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<IEnumerable<Pet>> GetPetsByOwnerAsync(string ownerId);
    Task<bool> IsFavoriteAsync(string userId, int petId);
    Task AddFavoriteAsync(string userId, int petId);
    Task RemoveFavoriteAsync(string userId, int petId);
    Task<IEnumerable<Pet>> GetFavoritesAsync(string userId);
}
