
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Models;

namespace StockManager.Web.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Voorbeeldcategorieën toevoegen als ze nog niet bestaan
            string[] categoryNames =
            {
                "Elektronica",
                "Kantoorbenodigdheden",
                "Voeding"
            };

            foreach (var categoryName in categoryNames)
            {
                bool categoryExists = await context.Categories
                    .AnyAsync(category => category.Name == categoryName);

                if (!categoryExists)
                {
                    context.Categories.Add(new Category
                    {
                        Name = categoryName,
                        Description = "Automatisch aangemaakte voorbeeldcategorie."
                    });
                }
            }

            await context.SaveChangesAsync();

            // Voorbeeldproducten toevoegen als ze nog niet bestaan
            var exampleProducts = new[]
            {
                new
                {
                    Name = "Draadloze muis",
                    Description = "Draadloze computermuis",
                    Price = 24.99m,
                    Quantity = 20,
                    CategoryName = "Elektronica"
                },
                new
                {
                    Name = "USB-C kabel",
                    Description = "USB-C oplaadkabel",
                    Price = 12.50m,
                    Quantity = 30,
                    CategoryName = "Elektronica"
                },
                new
                {
                    Name = "Notitieboek",
                    Description = "Notitieboek voor kantoor",
                    Price = 4.99m,
                    Quantity = 50,
                    CategoryName = "Kantoorbenodigdheden"
                }
            };

            foreach (var example in exampleProducts)
            {
                bool productExists = await context.Products
                    .AnyAsync(product => product.Name == example.Name);

                if (!productExists)
                {
                    var category = await context.Categories
                        .FirstAsync(category =>
                            category.Name == example.CategoryName);

                    context.Products.Add(new Product
                    {
                        Name = example.Name,
                        Description = example.Description,
                        Price = example.Price,
                        Quantity = example.Quantity,
                        CategoryId = category.Id
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
