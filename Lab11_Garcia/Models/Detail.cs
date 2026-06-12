using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab11_Garcia.Models
{
    public class Detail
    {
        [Key]
        public int IdDetails { get; set; }

        // FK -> Products
        public int ProductsIdProducts { get; set; }

        // FK -> Invoices
        public int InvoicesIdInvoices { get; set; }

        public int Amount { get; set; }

        public double Price { get; set; }

        public double SubTotal { get; set; }

        // Soft delete: true = visible, false = "eliminado"
        public bool Active { get; set; } = true;

        [ForeignKey(nameof(ProductsIdProducts))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(InvoicesIdInvoices))]
        public Invoice? Invoice { get; set; }
    }
}
