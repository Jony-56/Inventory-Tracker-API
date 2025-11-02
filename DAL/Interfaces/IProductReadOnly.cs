using System.Collections.Generic;
using DAL.EF.Tables;

namespace DAL.Interfaces
{
    public interface IProductReadOnly
    {
        List<Product> GetByCategoryId(int categoryId);
        List<Product> GetBySupplierId(int supplierId);
        List<Product> GetByNameContains(string keyword);
    }
}
