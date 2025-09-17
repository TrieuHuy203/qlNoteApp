using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace qlNoteApp.Models
{
  [Table("Tknote")]
  public class UserNote
  {
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; }

    [Required]
    [StringLength(100)]
    public string PasswordHash { get; set; }

    [Required]
    [StringLength(100)]
    public string Email { get; set; }

    [Required]
    [StringLength(20)]
    public string Role { get; set; } // Lưu vai trò: User hoặc Admin
    public DateTime JoinDate { get; set; } // ngày dăng ký
    public bool IsActive { get; set; } // true: mở, false: khóa , tài khoản  or 1 = true, 0.  false
    }
}