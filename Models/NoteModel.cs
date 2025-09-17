using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace qlNoteApp.Models
{
    [Table("Note")]
    public class Note
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Ngày tạo ghi chú

        public DateTime UpdatedAt { get; set; } = DateTime.Now; // Ngày cập nhật ghi chú    

        // Khóa ngoại liên kết với người dùng
        public int UserId { get; set; }
        public virtual UserNote User { get; set; } // truy vấn thông tin user khi lấy ds
    }
}