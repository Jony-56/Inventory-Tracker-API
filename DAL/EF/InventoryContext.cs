using System.Data.Entity;
using DAL.EF.Tables;

namespace DAL.EF
{
    public class InventoryContext : DbContext
    {
        public InventoryContext() : base("name=InventoryContext") { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
    }
}
