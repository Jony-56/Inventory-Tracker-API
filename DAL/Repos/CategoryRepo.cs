using System.Collections.Generic;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class CategoryRepo : Repo, IRepo<Category, int, Category>
    {
        public List<Category> GetAll()
        {
            var list = new List<Category>();
            foreach (var c in db.Categories) list.Add(c);
            return list;
        }

        public Category Get(int id)
        {
            foreach (var c in db.Categories) if (c.Id == id) return c;
            return null;
        }

        public Category Create(Category obj)
        {
            db.Categories.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Category Update(Category obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;
            ex.Name = obj.Name;
            db.SaveChanges();
            return ex;
        }

        public Category Delete(int id)
        {
            var ex = Get(id);
            if (ex != null)
            {
                db.Categories.Remove(ex);
                db.SaveChanges();
            }
            return ex;
        }
    }
}
