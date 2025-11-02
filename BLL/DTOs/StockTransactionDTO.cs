using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class StockTransactionDTO
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } // Purchase / Sale
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
