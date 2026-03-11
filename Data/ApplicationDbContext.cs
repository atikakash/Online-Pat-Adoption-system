using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlinePetAdoption.Models;

namespace OnlinePetAdoption.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
    public DbSet<Favorite> Favorites { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Dog", Description = "Friendly dogs looking for a home", Icon = "fa-dog" },
            new Category { CategoryId = 2, CategoryName = "Cat", Description = "Loving cats seeking adoption", Icon = "fa-cat" },
            new Category { CategoryId = 3, CategoryName = "Bird", Description = "Colorful birds ready for a new home", Icon = "fa-dove" },
            new Category { CategoryId = 4, CategoryName = "Rabbit", Description = "Soft and cuddly rabbits", Icon = "fa-paw" },
            new Category { CategoryId = 5, CategoryName = "Hamster", Description = "Small and adorable hamsters", Icon = "fa-paw" },
            new Category { CategoryId = 6, CategoryName = "Fish", Description = "Beautiful aquatic pets", Icon = "fa-fish" }
        );

        builder.Entity<Pet>().HasOne(p => p.Category)
            .WithMany(c => c.Pets)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Pet>().HasOne(p => p.Owner)
            .WithMany(u => u.Pets)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<AdoptionRequest>().HasOne(a => a.Pet)
            .WithMany(p => p.AdoptionRequests)
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<AdoptionRequest>().HasOne(a => a.User)
            .WithMany(u => u.AdoptionRequests)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Favorite>().HasIndex(f => new { f.UserId, f.PetId }).IsUnique();

        builder.Entity<Favorite>().HasOne(f => f.Pet)
            .WithMany(p => p.Favorites)
            .HasForeignKey(f => f.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Favorite>().HasOne(f => f.User)
            .WithMany(u => u.Favorites)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
