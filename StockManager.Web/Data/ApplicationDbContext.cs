
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Models;

namespace StockManager.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<StockTransaction> StockTransactions { get; set; }
    }
}
