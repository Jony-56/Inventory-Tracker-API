using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class InventoryReportServices
    {
        public static InventorySummaryDTO GetSummary()
        {
            var products = DataAccessFactory.ProductData().GetAll();
            var suppliers = DataAccessFactory.SupplierData().GetAll();

            decimal totalValue = 0;
            int lowStock = 0;

            foreach (var p in products)
            {
                totalValue += p.Price * p.Quantity;
                if (p.Quantity < 10) lowStock++;
            }

            return new InventorySummaryDTO
            {
                TotalInventoryValue = totalValue,
                TotalProducts = products.Count,
                TotalSuppliers = suppliers.Count,
                LowStockCount = lowStock
            };
        }
    }
}
