using BasicEcommerce.DataAccess.Data;
using BasicEcommerce.Models;
using BasicEcommerce.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BasicEcommerce.Tests.Repositories
{
    public class RepositoryTests
    {
        private BasicCommerceDbContext GetDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<BasicCommerceDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new BasicCommerceDbContext(options);
        }

        [Fact]
        public async Task Add_AddsEntityToDbSet()
        {
            var context = GetDbContext(nameof(Add_AddsEntityToDbSet));
            var repo = new Repository<Category>(context);
            var category = new Category { Name = "Test", DisplayOrder = 1 };

            await repo.Add(category);
            await repo.Save();

            Assert.Single(context.Categories);
            Assert.Equal("Test", context.Categories.First().Name);
        }

        [Fact]
        public async Task Remove_RemovesEntityFromDbSet()
        {
            var context = GetDbContext(nameof(Remove_RemovesEntityFromDbSet));
            var category = new Category { Name = "Test", DisplayOrder = 1 };
            context.Categories.Add(category);
            context.SaveChanges();

            var repo = new Repository<Category>(context);
            await repo.Remove(category);
            await repo.Save();

            Assert.Empty(context.Categories);
        }

        [Fact]
        public async Task RemoveRange_RemovesEntitiesFromDbSet()
        {
            var context = GetDbContext(nameof(RemoveRange_RemovesEntitiesFromDbSet));
            var categories = new List<Category>
            {
                new Category { Name = "A", DisplayOrder = 1 },
                new Category { Name = "B", DisplayOrder = 2 }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var repo = new Repository<Category>(context);
            repo.RemoveRange(categories);
            await repo.Save();

            Assert.Empty(context.Categories);
        }

        [Fact]
        public async Task Get_ReturnsEntityMatchingFilter()
        {
            var context = GetDbContext(nameof(Get_ReturnsEntityMatchingFilter));
            var category = new Category { Name = "Test", DisplayOrder = 1 };
            context.Categories.Add(category);
            context.SaveChanges();

            var repo = new Repository<Category>(context);
            var result = await repo.Get(c => c.Name == "Test");

            Assert.NotNull(result);
            Assert.Equal("Test", result.Name);
        }

        [Fact]
        public async Task GetAll_ReturnsAllEntities()
        {
            var context = GetDbContext(nameof(GetAll_ReturnsAllEntities));
            context.Categories.AddRange(
                new Category { Name = "A", DisplayOrder = 1 },
                new Category { Name = "B", DisplayOrder = 2 }
            );
            context.SaveChanges();

            var repo = new Repository<Category>(context);
            var all = await repo.GetAll();

            Assert.Equal(2, all.Count());
        }

        [Fact]
        public async Task GetAll_WithIncludeProperties_ReturnsEntitiesWithIncludes()
        {
            var context = GetDbContext(nameof(GetAll_WithIncludeProperties_ReturnsEntitiesWithIncludes));
            var brand = new Brand { Name = "Brand1", CountryId = 1, Country = new Country { Name = "USA", CountryCode = "US" } };
            var product = new Product { Name = "P1", Price = 10, Brand = brand, BrandId = 1 };
            context.Brands.Add(brand);
            context.Products.Add(product);
            context.SaveChanges();

            var repo = new Repository<Product>(context);
            var products = await repo.GetAll("Brand");

            Assert.Single(products);
            Assert.NotNull(products.ElementAt(0).Brand);
            Assert.Equal("Brand1", products.ElementAt(0).Brand.Name);
        }

        [Fact]
        public async Task Update_UpdatesEntityInDbSet()
        {
            var context = GetDbContext(nameof(Update_UpdatesEntityInDbSet));
            var category = new Category { Name = "Old", DisplayOrder = 1 };
            context.Categories.Add(category);
            context.SaveChanges();

            var repo = new Repository<Category>(context);
            category.Name = "New";
            await repo.Update(category);
            await repo.Save();

            var updated = context.Categories.First();
            Assert.Equal("New", updated.Name);
        }

        [Fact]
        public async Task Save_PersistsChanges()
        {
            var context = GetDbContext(nameof(Save_PersistsChanges));
            var repo = new Repository<Category>(context);
            var category = new Category { Name = "Test", DisplayOrder = 1 };

            await repo.Add(category);
            await repo.Save();

            Assert.Single(context.Categories);
        }
    }
}
