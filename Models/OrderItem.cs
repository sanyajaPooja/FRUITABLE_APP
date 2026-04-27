using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace fruitable_app.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public string? Image { get; set; }   // ✅ ADD

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? SelectedWeight { get; set; }  // ✅ ADD
    }
}