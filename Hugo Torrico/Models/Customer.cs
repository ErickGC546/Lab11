using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hugo_Torrico.Models
{
    public class Customer
    {
        [Key]
        public int IdCustomers { get; set; }

        [MaxLength(45)]
        public string? FirstName { get; set; }

        [MaxLength(45)]
        public string? LastName { get; set; }

        [MaxLength(45)]
        public string? DocumentNumber { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public ICollection<Invoice>? Invoices { get; set; }
    }
}