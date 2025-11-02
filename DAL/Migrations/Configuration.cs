namespace DAL.Migrations
{
    using DAL.EF;
    using DAL.EF.Tables;
    using System;
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<InventoryContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(InventoryContext context)
        {
            // ---- Categories (manual upsert without LINQ) ----
            EnsureCategory(context, "Electronics");
            EnsureCategory(context, "Groceries");
            EnsureCategory(context, "Clothing");

            context.SaveChanges();

            // ---- Suppliers ----
            EnsureSupplier(context, "ACME Supply", "acme@example.com");
            EnsureSupplier(context, "Fresh Foods Ltd.", "fresh@example.com");

            context.SaveChanges();

            // Fetch ids (manual loop)
            int catElectronicsId = FindCategoryId(context, "Electronics");
            int catGroceriesId = FindCategoryId(context, "Groceries");
            int supAcmeId = FindSupplierId(context, "ACME Supply");
            int supFreshId = FindSupplierId(context, "Fresh Foods Ltd.");

            // ---- Products ----
            EnsureProduct(context, "Laptop", 850.00m, 20, catElectronicsId, supAcmeId);
            EnsureProduct(context, "Headphones", 50.00m, 100, catElectronicsId, supAcmeId);
            EnsureProduct(context, "Apples (1kg)", 3.20m, 60, catGroceriesId, supFreshId);

            context.SaveChanges();

            // Get product ids
            int laptopId = FindProductId(context, "Laptop");
            int headphonesId = FindProductId(context, "Headphones");
            int applesId = FindProductId(context, "Apples (1kg)");

            // ---- Transactions (sample history) ----
            EnsureTransaction(context, laptopId, new DateTime(2025, 10, 01), "Purchase", 10, 800m);
            EnsureTransaction(context, laptopId, new DateTime(2025, 10, 02), "Sale", 3, 900m);

            EnsureTransaction(context, headphonesId, new DateTime(2025, 10, 01), "Purchase", 50, 40m);
            EnsureTransaction(context, headphonesId, new DateTime(2025, 10, 03), "Sale", 12, 60m);

            EnsureTransaction(context, applesId, new DateTime(2025, 10, 04), "Purchase", 30, 2.8m);

            context.SaveChanges();
        }

        // ---------- Helpers (no LINQ) ----------
        private void EnsureCategory(InventoryContext ctx, string name)
        {
            foreach (var c in ctx.Categories) if (c.Name == name) return;
            ctx.Categories.Add(new Category { Name = name });
        }

        private void EnsureSupplier(InventoryContext ctx, string name, string contact)
        {
            foreach (var s in ctx.Suppliers) if (s.Name == name) return;
            ctx.Suppliers.Add(new Supplier { Name = name, Contact = contact });
        }

        private void EnsureProduct(InventoryContext ctx, string name, decimal price, int qty, int catId, int supId)
        {
            foreach (var p in ctx.Products) if (p.Name == name) return;
            ctx.Products.Add(new Product
            {
                Name = name,
                Price = price,
                Quantity = qty,
                CategoryId = catId,
                SupplierId = supId
            });
        }

        private void EnsureTransaction(InventoryContext ctx, int productId, DateTime date, string type, int qty, decimal unitPrice)
        {
            foreach (var t in ctx.StockTransactions)
            {
                if (t.ProductId == productId && t.Date == date && t.Type == type && t.Quantity == qty && t.UnitPrice == unitPrice)
                    return;
            }
            ctx.StockTransactions.Add(new StockTransaction
            {
                ProductId = productId,
                Date = date,
                Type = type,
                Quantity = qty,
                UnitPrice = unitPrice
            });
        }

        private int FindCategoryId(InventoryContext ctx, string name)
        {
            foreach (var c in ctx.Categories) if (c.Name == name) return c.Id;
            return 0;
        }

        private int FindSupplierId(InventoryContext ctx, string name)
        {
            foreach (var s in ctx.Suppliers) if (s.Name == name) return s.Id;
            return 0;
        }

        private int FindProductId(InventoryContext ctx, string name)
        {
            foreach (var p in ctx.Products) if (p.Name == name) return p.Id;
            return 0;
        }
    }
}
