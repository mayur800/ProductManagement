using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagement.Models
{
    public class Product
    {
        [Key]
        public int ProductNo { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public decimal CostPrice { get; set; }

        [Required]
        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesPrice { get; set; }
    }
}
