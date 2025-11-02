using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.EF.Tables
{
    public class Product
    {
        [Key] public int Id { get; set; }
        [Required] public string Name { get; set; }

      //  [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Current stock on hand
        public int Quantity { get; set; }

        // FKs
        [ForeignKey("Category")] public int CategoryId { get; set; }
        [ForeignKey("Supplier")] public int SupplierId { get; set; }

        // Navigation
        public virtual Category Category { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual ICollection<StockTransaction> Transactions { get; set; }
    }
}
