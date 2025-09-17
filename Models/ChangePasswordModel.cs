using System.ComponentModel.DataAnnotations;

namespace qlNoteApp.Models
{
    public class ChangePasswordModel
    {
        [Required]
        public string OldPassword { get; set; } // Mật khẩu cũ
        [Required]
        public string NewPassword { get; set; } // Mật khẩu mới
        [Required]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } // Xác nhận mật khẩu mới
    }
}   