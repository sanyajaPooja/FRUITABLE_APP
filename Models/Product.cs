using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace fruitable_app.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        //public decimal Price { get; set; }

        public string? Image { get; set; }

        // Price per KG
        public decimal PricePerKg { get; set; }
        public string? Description { get; set; }
        
        public int CategoryId { get; set; }
        //public string? CategoryName { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

    }
}