using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }
        
        public int UserId { get; set; }
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public decimal Price { get; set; }

        public string? Image { get; set; }

        public int Quantity { get; set; }
        public string SelectedWeight { get; set; }
    }
}