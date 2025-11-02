using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Tables
{
    public class StockTransaction
    {
        [Key] public int Id { get; set; }

        [ForeignKey("Product")] public int ProductId { get; set; }
        public DateTime Date { get; set; }

        // "Purchase" or "Sale" (store exact text; BLL can validate)
        [Required] public string Type { get; set; }

        public int Quantity { get; set; }

        // Optional unit cost (useful for reports)
       // [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        // Navigation
        public virtual Product Product { get; set; }
    }
}
