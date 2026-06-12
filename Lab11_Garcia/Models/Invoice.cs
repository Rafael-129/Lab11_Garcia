using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Lab11_Garcia.Models
{
    public class Invoice
    {
        [Key]
        public int IdInvoices { get; set; }

        // FK -> Customers
        public int CustomersIdCustomers { get; set; }

        public DateTime Date { get; set; }

        [MaxLength(45)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public double Total { get; set; }

        // Soft delete: true = visible, false = "eliminado"
        public bool Active { get; set; } = true;

        [ForeignKey(nameof(CustomersIdCustomers))]
        public Customer? Customer { get; set; }

        [JsonIgnore]
        public ICollection<Detail>? Details { get; set; }
    }
}
