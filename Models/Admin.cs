using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}