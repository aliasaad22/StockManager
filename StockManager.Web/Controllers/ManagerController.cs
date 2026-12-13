
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),

                TotalCategories = await _context.Categories.CountAsync(),

                TotalStock = await _context.Products
                    .SumAsync(product => (int?)product.Quantity) ?? 0,

                TotalStockValue = await _context.Products
                    .SumAsync(product => (decimal?)(product.Price * product.Quantity)) ?? 0,

                LowStockProducts = await _context.Products
                    .CountAsync(product => product.Quantity <= 5),

                RecentTransactions = await _context.StockTransactions
                    .Include(transaction => transaction.Product)
                    .OrderByDescending(transaction => transaction.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }
    }
}
