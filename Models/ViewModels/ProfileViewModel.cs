using System.ComponentModel.DataAnnotations;

namespace fruitable_app.Models.ViewModels
{
    public class ProfileViewModel
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        public string? Phone { get; set; }

        public string? ProfileImage { get; set; }   // ✅ ye zaroor hona chahiye

        public IFormFile? ProfileImageFile { get; set; }

        // PASSWORD CHANGE
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
