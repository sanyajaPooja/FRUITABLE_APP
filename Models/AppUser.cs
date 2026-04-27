using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models
{
    public class AppUser
    {
        [Key]
        public int UserId { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }
        public string? ProfileImage { get; set; }

        // ADD THESE 👇
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? ResetOTP { get; set; }
        public DateTime? OTPExpiry { get; set; }
    }
}