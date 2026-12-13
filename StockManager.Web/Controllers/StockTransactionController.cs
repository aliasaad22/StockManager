
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class StockTransactionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockTransactionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Alle voorraadtransacties bekijken
        public async Task<IActionResult> Index()
        {
            var transactions = await _context.StockTransactions
                .Include(transaction => transaction.Product)
                .OrderByDescending(transaction => transaction.CreatedAt)
                .ToListAsync();

            return View(transactions);
        }

        // Formulier om een voorraadtransactie aan te maken
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadProductsAsync();

            return View();
        }

        // Voorraadtransactie opslaan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockTransactionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(model.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("ProductId", "Het geselecteerde product bestaat niet.");
                }
                else if (model.Type == "Uit" && product.Quantity < model.Quantity)
                {
                    ModelState.AddModelError("Quantity", "Er is onvoldoende voorraad beschikbaar.");
                }
                else if (model.Type != "In" && model.Type != "Uit")
                {
                    ModelState.AddModelError("Type", "Ongeldig transactietype.");
                }
                else
                {
                    if (model.Type == "In")
                    {
                        product.Quantity += model.Quantity;
                    }
                    else
                    {
                        product.Quantity -= model.Quantity;
                    }

                    var transaction = new StockTransaction
                    {
                        Type = model.Type,
                        Quantity = model.Quantity,
                        ProductId = model.ProductId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.StockTransactions.Add(transaction);

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "De voorraad is succesvol aangepast.";

                    return RedirectToAction(nameof(Index));
                }
            }

            await LoadProductsAsync();

            return View(model);
        }

        // Producten ophalen voor de dropdown
        private async Task LoadProductsAsync()
        {
            var products = await _context.Products
                .OrderBy(product => product.Name)
                .ToListAsync();

            ViewBag.Products = new SelectList(
                products,
                "Id",
                "Name"
            );
        }
    }
}
