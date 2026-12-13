
using StockManager.Web.Models;

namespace StockManager.Web.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalCategories { get; set; }

        public int TotalStock { get; set; }

        public decimal TotalStockValue { get; set; }

        public int LowStockProducts { get; set; }

        public List<StockTransaction> RecentTransactions { get; set; } = new();
    }
}
