using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hugo_Torrico.Models
{
    public class Detail
    {
        [Key]
        public int IdDetails { get; set; }

        // Foreign keys
        public int Products_IdProducts { get; set; }
        [ForeignKey(nameof(Products_IdProducts))]
        public Product? Product { get; set; }

        public int Invoices_IdInvoices { get; set; }
        [ForeignKey(nameof(Invoices_IdInvoices))]
        public Invoice? Invoice { get; set; }

        public int Amount { get; set; }

        public float Price { get; set; }

        public float SubTotal { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;
    }
}