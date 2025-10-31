using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hugo_Torrico.Models
{
    public class Invoice
    {
        [Key]
        public int IdInvoices { get; set; }

        // Foreign key
        public int Customers_IdCustomers { get; set; }
        [ForeignKey(nameof(Customers_IdCustomers))]
        public Customer? Customer { get; set; }

        public DateTime Date { get; set; }

        [MaxLength(45)]
        public string? InvoiceNumber { get; set; }

        public float Total { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navigation
        public ICollection<Detail>? Details { get; set; }
    }
}