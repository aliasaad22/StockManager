
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace StockManager.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Alle producten ophalen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .Include(product => product.Category)
                .OrderBy(product => product.Name)
                .ToListAsync();

            return Ok(products);
        }

        // Eén product ophalen
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPut("{id}/stock")]
        public async Task<IActionResult> UpdateStock(
            int id,
            StockUpdateRequest request)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product niet gevonden."
                });
            }

            if (request.Type != "In" && request.Type != "Uit")
            {
                return BadRequest(new
                {
                    message = "Ongeldig transactietype."
                });
            }

            if (request.Type == "Uit" && product.Quantity < request.Quantity)
            {
                return BadRequest(new
                {
                    message = "Er is onvoldoende voorraad beschikbaar."
                });
            }

            if (request.Type == "In")
            {
                product.Quantity += request.Quantity;
            }
            else
            {
                product.Quantity -= request.Quantity;
            }

            var transaction = new StockTransaction
            {
                Type = request.Type,
                Quantity = request.Quantity,
                ProductId = product.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.StockTransactions.Add(transaction);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "De voorraad is succesvol aangepast.",
                productId = product.Id,
                productName = product.Name,
                newQuantity = product.Quantity
            });
        }

    }
    
}
