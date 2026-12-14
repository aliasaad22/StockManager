
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockManager.Web.Data;
using StockManager.Web.Models;

namespace StockManager.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockTransactionsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockTransactionsApiController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Alle voorraadtransacties ophalen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockTransaction>>> GetTransactions()
        {
            var transactions = await _context.StockTransactions
            .Include(transaction => transaction.Product)
            .ThenInclude(product => product!.Category)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .ToListAsync();

            return Ok(transactions);
        }

        // Eén voorraadtransactie ophalen
        [HttpGet("{id}")]
        public async Task<ActionResult<StockTransaction>> GetTransaction(int id)
        {
            var transaction = await _context.StockTransactions
            .Include(transaction => transaction.Product)
            .ThenInclude(product => product!.Category)
            .FirstOrDefaultAsync(transaction => transaction.Id == id);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Voorraadtransactie niet gevonden."
                });
            }

            return Ok(transaction);
        }
    }
}
