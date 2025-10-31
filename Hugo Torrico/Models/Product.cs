using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hugo_Torrico.Models
{
    public class Product
    {
        [Key]
        public int IdProducts { get; set; }

        [MaxLength(45)]
        public string? Name { get; set; }

        public float Price { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public ICollection<Detail>? Details { get; set; }
    }
}