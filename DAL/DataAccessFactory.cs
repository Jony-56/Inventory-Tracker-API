using DAL.Interfaces;
using DAL.Repos;
using DAL.EF.Tables;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<Category, int, Category> CategoryData() { return new CategoryRepo(); }
        public static IRepo<Supplier, int, Supplier> SupplierData() { return new SupplierRepo(); }
        public static IRepo<Product, int, Product> ProductData() { return new ProductRepo(); }
        public static IRepo<StockTransaction, int, StockTransaction> TransactionData() { return new StockTransactionRepo(); }

        // Read-only helpers
        public static IProductReadOnly ProductReadOnly() { return new ProductRepo(); }
        public static ITransactionReadOnly TransactionReadOnly() { return new StockTransactionRepo(); }
    }
}
