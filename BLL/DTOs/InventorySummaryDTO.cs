using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class InventorySummaryDTO
    {
        public decimal TotalInventoryValue { get; set; }
        public int TotalProducts { get; set; }
        public int TotalSuppliers { get; set; }
        public int LowStockCount { get; set; }
    }
}
