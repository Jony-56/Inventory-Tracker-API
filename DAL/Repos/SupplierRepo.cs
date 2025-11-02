using System.Collections.Generic;
using DAL.EF.Tables;
using DAL.Interfaces;

namespace DAL.Repos
{
    public class SupplierRepo : Repo, IRepo<Supplier, int, Supplier>
    {
        public List<Supplier> GetAll()
        {
            var list = new List<Supplier>();
            foreach (var s in db.Suppliers) list.Add(s);
            return list;
        }

        public Supplier Get(int id)
        {
            foreach (var s in db.Suppliers) if (s.Id == id) return s;
            return null;
        }

        public Supplier Create(Supplier obj)
        {
            db.Suppliers.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Supplier Update(Supplier obj)
        {
            var ex = Get(obj.Id);
            if (ex == null) return null;
            ex.Name = obj.Name;
            ex.Contact = obj.Contact;
            db.SaveChanges();
            return ex;
        }

        public Supplier Delete(int id)
        {
            var ex = Get(id);
            if (ex != null)
            {
                db.Suppliers.Remove(ex);
                db.SaveChanges();
            }
            return ex;
        }
    }
}
