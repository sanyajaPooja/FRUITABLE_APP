using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int UserId { get; set; }

        public string? Name { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending";

        public List<OrderItem> OrderItems { get; set; }
    }
}








//using System.ComponentModel.DataAnnotations;

//namespace fruitable_app.Models
//{
//    public class Order
//    {
//        [Key]
//        public int Id { get; set; }

//        public int UserId { get; set; }

//        public string? ProductName { get; set; }

//        public int Quantity { get; set; }

//        public double TotalAmount { get; set; }

//        public DateTime OrderDate { get; set; } = DateTime.Now;

//        public string? Status { get; set; } = "Pending";
//    }
//}