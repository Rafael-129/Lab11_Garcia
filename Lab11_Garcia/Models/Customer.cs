using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab11_Garcia.Models
{
    public class Customer
    {
        [Key]
        public int IdCustomers { get; set; }

        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(45)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(45)]
        public string DocumentNumber { get; set; } = string.Empty;

        // Soft delete: true = visible, false = "eliminado"
        public bool Active { get; set; } = true;

        [JsonIgnore]
        public ICollection<Invoice>? Invoices { get; set; }
    }
}
