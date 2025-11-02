using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.EF.Tables
{
    public class Category
    {
        [Key] public int Id { get; set; }
        [Required] public string Name { get; set; }

        // Navigation
        public virtual ICollection<Product> Products { get; set; }
    }
}
