using System;
using System.Collections.Generic;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class StockTransactionRepo : Repo, IRepo<StockTransaction, int, StockTransaction>, ITransactionReadOnly
    {
        public List<StockTransaction> GetAll()
        {
            var list = new List<StockTransaction>();
            foreach (var t in db.StockTransactions) list.Add(t);
            return list;
        }

        public StockTransaction Get(int id)
        {
            foreach (var t in db.StockTransactions) if (t.Id == id) return t;
            return null;
        }

        public StockTransaction Create(StockTransaction obj)
        {
            db.StockTransactions.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public StockTransaction Update(StockTransaction obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;

            ex.ProductId = obj.ProductId;
            ex.Date = obj.Date;
            ex.Type = obj.Type;
            ex.Quantity = obj.Quantity;
            ex.UnitPrice = obj.UnitPrice;
            db.SaveChanges();
            return ex;
        }

        public StockTransaction Delete(int id)
        {
            var ex = Get(id);
            if (ex != null)
            {
                db.StockTransactions.Remove(ex);
                db.SaveChanges();
            }
            return ex;
        }

        // -------- Read-only helpers (pure data access) --------
        public List<StockTransaction> GetByProductId(int productId)
        {
            var list = new List<StockTransaction>();
            foreach (var t in db.StockTransactions)
            {
                if (t.ProductId == productId) list.Add(t);
            }
            return list;
        }

        public List<StockTransaction> GetBetweenDates(DateTime from, DateTime to)
        {
            var list = new List<StockTransaction>();
            foreach (var t in db.StockTransactions)
            {
                if (t.Date >= from && t.Date <= to) list.Add(t);
            }
            return list;
        }
    }
}
