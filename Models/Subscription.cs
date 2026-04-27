using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }

        public string? Email { get; set; }
    }
}
