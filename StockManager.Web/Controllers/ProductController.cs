
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Alle producten bekijken
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(product => product.Category)
                .OrderBy(product => product.Name)
                .ToListAsync();

            return View(products);
        }

        // Formulier om een product toe te voegen
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();

            return View();
        }

        // Nieuw product opslaan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);

                await _context.SaveChangesAsync();

                TempData["Success"] = "Het product is succesvol toegevoegd.";

                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();

            return View(product);
        }

        // Formulier om een product te bewerken
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();

            return View(product);
        }

        // Gewijzigd product opslaan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);

                await _context.SaveChangesAsync();

                TempData["Success"] = "Het product is succesvol gewijzigd.";

                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();

            return View(product);
        }

        // Bevestigingspagina om een product te verwijderen
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // Product definitief verwijderen
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Het product is succesvol verwijderd.";

            return RedirectToAction(nameof(Index));
        }

        // Categorieën ophalen voor de dropdown
        private async Task LoadCategoriesAsync()
        {
            var categories = await _context.Categories
                .OrderBy(category => category.Name)
                .ToListAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name"
            );
        }
    }
}
