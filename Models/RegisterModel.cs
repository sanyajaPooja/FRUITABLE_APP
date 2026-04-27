using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class RegisterModel
    {
        [Required]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        // Optional (tumne comment kiya hai)
        // public string ConfirmPassword { get; set; }
    }
}