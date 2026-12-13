
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Alle categorieën bekijken
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .OrderBy(category => category.Name)
                .ToListAsync();

            return View(categories);
        }

        // Formulier om een categorie toe te voegen
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Nieuwe categorie opslaan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);

                await _context.SaveChangesAsync();

                TempData["Success"] = "De categorie is succesvol toegevoegd.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // Formulier om een categorie te bewerken
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // Gewijzigde categorie opslaan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _context.Categories.Update(category);

                await _context.SaveChangesAsync();

                TempData["Success"] = "De categorie is succesvol gewijzigd.";

                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }
        // Bevestigingspagina om een categorie te verwijderen
[HttpGet]
public async Task<IActionResult> Delete(int id)
{
    var category = await _context.Categories.FindAsync(id);

    if (category == null)
    {
        return NotFound();
    }

    return View(category);
}

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return NotFound();
        }

        _context.Categories.Remove(category);

        await _context.SaveChangesAsync();

        TempData["Success"] = "De categorie is succesvol verwijderd.";

        return RedirectToAction(nameof(Index));
    }
    }
}
