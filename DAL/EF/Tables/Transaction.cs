using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Transaction
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } // "Purchase" or "Sale"
        public int Quantity { get; set; }

        public virtual Product Product { get; set; }
    }

}
