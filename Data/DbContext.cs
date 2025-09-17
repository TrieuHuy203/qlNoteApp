using Microsoft.EntityFrameworkCore;
using qlNoteApp.Models;

namespace qlNoteApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserNote> UserNotes { get; set; }
          public DbSet<Note> Notes { get; set; } // Kết nối với bảng Note
    }
}