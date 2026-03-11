using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Data;
using OnlinePetAdoption.Models;

namespace OnlinePetAdoption.Data;

public class SeedData
{
    public static async Task Initialize(IServiceProvider services, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        await roleManager.CreateAsync(new IdentityRole("Admin"));
        await roleManager.CreateAsync(new IdentityRole("Shelter"));
        await roleManager.CreateAsync(new IdentityRole("Adopter"));

        var adminEmail = "admin@petadopt.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                Name = "System Admin",
                Email = adminEmail,
                UserName = adminEmail,
                Role = "Admin",
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        var shelterEmail = "shelter@petadopt.com";
        var shelter = await userManager.FindByEmailAsync(shelterEmail);
        if (shelter == null)
        {
            shelter = new ApplicationUser
            {
                Name = "Happy Paws Shelter",
                Email = shelterEmail,
                UserName = shelterEmail,
                Role = "Shelter",
                PhoneNumber = "555-0100",
                Address = "123 Pet Street, Animal City",
                CreatedAt = DateTime.Now
            };
            await userManager.CreateAsync(shelter, "Shelter123!");
            await userManager.AddToRoleAsync(shelter, "Shelter");
        }

        if (!context.Pets.Any())
        {
            var dogCategory = await context.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Dog");
            var catCategory = await context.Categories.FirstOrDefaultAsync(c => c.CategoryName == "Cat");

            if (dogCategory != null)
            {
                context.Pets.Add(new Pet
                {
                    PetName = "Buddy",
                    CategoryId = dogCategory.CategoryId,
                    Breed = "Golden Retriever",
                    Age = 24,
                    Gender = "Male",
                    Description = "Buddy is a friendly and energetic Golden Retriever who loves to play fetch and go on long walks. He's great with kids and other pets.",
                    ImagePath = "/images/pets/buddy.jpg",
                    VaccinationStatus = "Vaccinated",
                    Location = "Animal City",
                    OwnerId = shelter.Id,
                    Status = "Available",
                    CreatedAt = DateTime.Now
                });

                context.Pets.Add(new Pet
                {
                    PetName = "Max",
                    CategoryId = dogCategory.CategoryId,
                    Breed = "German Shepherd",
                    Age = 36,
                    Gender = "Male",
                    Description = "Max is a loyal and intelligent German Shepherd. He's well-trained and would make an excellent family guardian.",
                    ImagePath = "/images/pets/max.jpg",
                    VaccinationStatus = "Vaccinated",
                    Location = "Animal City",
                    OwnerId = shelter.Id,
                    Status = "Available",
                    CreatedAt = DateTime.Now
                });
            }

            if (catCategory != null)
            {
                context.Pets.Add(new Pet
                {
                    PetName = "Luna",
                    CategoryId = catCategory.CategoryId,
                    Breed = "Persian",
                    Age = 18,
                    Gender = "Female",
                    Description = "Luna is a calm and affectionate Persian cat. She loves to be petted and enjoys a quiet environment.",
                    ImagePath = "/images/pets/luna.jpg",
                    VaccinationStatus = "Vaccinated",
                    Location = "Animal City",
                    OwnerId = shelter.Id,
                    Status = "Available",
                    CreatedAt = DateTime.Now
                });

                context.Pets.Add(new Pet
                {
                    PetName = "Oliver",
                    CategoryId = catCategory.CategoryId,
                    Breed = "Tabby",
                    Age = 12,
                    Gender = "Male",
                    Description = "Oliver is a playful and curious Tabby cat. He gets along well with other cats and loves interactive toys.",
                    ImagePath = "/images/pets/oliver.jpg",
                    VaccinationStatus = "Vaccinated",
                    Location = "Animal City",
                    OwnerId = shelter.Id,
                    Status = "Available",
                    CreatedAt = DateTime.Now
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
