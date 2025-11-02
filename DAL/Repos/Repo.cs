using DAL.EF;

namespace DAL.Repos
{
    public class Repo
    {
        public InventoryContext db;
        public Repo()
        {
            db = new InventoryContext();
        }
    }
}
