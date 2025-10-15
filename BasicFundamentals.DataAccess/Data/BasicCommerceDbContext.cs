using BasicEcommerce.Models;
using BasicEcommerce.Models.Order;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BasicEcommerce.DataAccess.Data
{
    public class BasicCommerceDbContext : IdentityDbContext
    {
        public BasicCommerceDbContext(DbContextOptions<BasicCommerceDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var fullSusCategory = new Category { Id = 2, Name = "Full Suspension Mountain Bike", DisplayOrder = 2 };
            var ebike = new Category { Id = 3, Name = "Electric Mountain Bike", DisplayOrder = 3 };
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Mountain Bike", DisplayOrder = 1 },
                fullSusCategory,
                ebike
                );

            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "Taiwan", CountryCode = "TW" },
                new Country { Id = 2, Name = "China", CountryCode = "CN" },
                new Country { Id = 3, Name = "Philippines", CountryCode = "PH" },
                new Country { Id = 4, Name = "USA", CountryCode = "US" },
                new Country { Id = 5, Name = "New Zealand", CountryCode = "NZ" },
                new Country { Id = 6, Name = "Canada", CountryCode = "CA" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "Giant", CountryId = 1 },
                new Brand { Id = 2, Name = "Specialized", CountryId = 4 },
                new Brand { Id = 3, Name = "Intense Cycles", CountryId = 4 },
                new Brand { Id = 4, Name = "Nukeproof", CountryId = 5 },
                new Brand { Id = 5, Name = "Revel", CountryId = 4 },
                new Brand { Id = 6, Name = "Trek", CountryId = 4 }
            );



            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Mega 297", Description = "A mullet enduro bike", BrandId = 4, Price = 5000 },
                new Product { Id = 2, Name = "Rascal v2", Description = "A 140mm and 130mm travel trail bike", BrandId = 5, Price = 5000 },
                new Product { Id = 3, Name = "Rail 3", Description = "An ebike of 150mm travel on the rear", BrandId = 6, Price = 8000 }
            );

            // Seed Join Table (Product ↔ Category)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.Categories)
                .WithMany(c => c.Products)
                .UsingEntity(j => j.HasData(
                    new { ProductsId = 1, CategoriesId = fullSusCategory.Id },
                    new { ProductsId = 2, CategoriesId = fullSusCategory.Id },
                    new { ProductsId = 3, CategoriesId = fullSusCategory.Id },
                    new { ProductsId = 3, CategoriesId = ebike.Id }
                ));
        }
    }
}
