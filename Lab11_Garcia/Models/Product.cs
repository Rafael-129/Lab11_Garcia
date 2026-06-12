using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab11_Garcia.Models
{
    public class Product
    {
        [Key]
        public int IdProducts { get; set; }

        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;

        public double Price { get; set; }

        // Soft delete: true = visible, false = "eliminado"
        public bool Active { get; set; } = true;

        [JsonIgnore]
        public ICollection<Detail>? Details { get; set; }
    }
}
