using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.EF.Tables
{
    public class Supplier
    {
        [Key] public int Id { get; set; }
        [Required] public string Name { get; set; }
        public string Contact { get; set; }

        // Navigation
        public virtual ICollection<Product> Products { get; set; }
    }
}
