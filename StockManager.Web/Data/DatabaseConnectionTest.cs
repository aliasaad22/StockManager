
using Microsoft.EntityFrameworkCore;

namespace StockManager.Web.Data
{
    public class DatabaseConnectionTest
    {
        private readonly ApplicationDbContext _context;

        public DatabaseConnectionTest(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanConnectAsync()
        {
            return await _context.Database.CanConnectAsync();
        }
    }
}
