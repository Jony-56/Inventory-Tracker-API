using System.Collections.Generic;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class ProductRepo : Repo, IRepo<Product, int, Product>, IProductReadOnly
    {
        public List<Product> GetAll()
        {
            var list = new List<Product>();
            foreach (var p in db.Products) list.Add(p);
            return list;
        }

        public Product Get(int id)
        {
            foreach (var p in db.Products) if (p.Id == id) return p;
            return null;
        }

        public Product Create(Product obj)
        {
            db.Products.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Product Update(Product obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;

            ex.Name = obj.Name;
            ex.Price = obj.Price;
            ex.Quantity = obj.Quantity;
            ex.CategoryId = obj.CategoryId;
            ex.SupplierId = obj.SupplierId;
            db.SaveChanges();
            return ex;
        }

        public Product Delete(int id)
        {
            var ex = Get(id);
            if (ex != null)
            {
                db.Products.Remove(ex);
                db.SaveChanges();
            }
            return ex;
        }

        // -------- Read-only helpers (pure data access) --------
        public List<Product> GetByCategoryId(int categoryId)
        {
            var list = new List<Product>();
            foreach (var p in db.Products)
            {
                if (p.CategoryId == categoryId) list.Add(p);
            }
            return list;
        }

        public List<Product> GetBySupplierId(int supplierId)
        {
            var list = new List<Product>();
            foreach (var p in db.Products)
            {
                if (p.SupplierId == supplierId) list.Add(p);
            }
            return list;
        }

        public List<Product> GetByNameContains(string keyword)
        {
            var list = new List<Product>();
            if (keyword == null) return list;

            var lower = keyword.ToLower();
            foreach (var p in db.Products)
            {
                var name = p.Name == null ? "" : p.Name.ToLower();
                bool contains = false;

                // manual substring check (no LINQ)
                if (name.Contains(lower)) contains = true;

                if (contains) list.Add(p);
            }
            return list;
        }
    }
}
