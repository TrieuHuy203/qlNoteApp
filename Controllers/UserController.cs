using Microsoft.AspNetCore.Mvc;
using qlNoteApp.Data;
using qlNoteApp.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
namespace qlNoteApp.Controllers
{
    public class UserController : Controller
    {
        // Action hiển thị trang Index cho User
        public IActionResult Index()
        {
            var username = Request.Cookies["Username"];
            ViewBag.Username = username; // truyền tên tài khoản sang view
            var role = Request.Cookies["Role"];
            if (string.IsNullOrEmpty(username) || role != "User")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // Hiển thị danh sách ghi chú của người dùng khớp với tài khoản đó
        public IActionResult Notes()
        {
            var username = Request.Cookies["Username"]; // Lấy tên người dùng từ cookie
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username); // Tìm người dùng trong cơ sở dữ liệu
            if (user == null) // Nếu không tìm thấy người dùng, chuyển hướng đến trang đăng nhập
            {
                return RedirectToAction("Login", "Account"); // Chuyển hướng đến trang đăng nhập
            }

            var notes = _context.Notes.Where(n => n.UserId == user.Id).ToList(); // Lấy danh sách ghi chú trong bảng Notes mà thuộc về user đang đăng nhập (so sánh UserId).
            return View(notes);
        }

        // action thêm ghi chú
        // Hiển thị form thêm ghi chú
        [HttpGet]
        public IActionResult CreateNote()
        {
            return View();
        }

        // Xử lý dữ liệu khi người dùng gửi form
        [HttpPost]
        public IActionResult CreateNote(Note note)
        {
            var username = Request.Cookies["Username"];
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            note.UserId = user.Id; // Gán ghi chú cho đúng người dùng
            note.CreatedAt = DateTime.Now;
            note.UpdatedAt = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.Notes.Add(note);
                _context.SaveChanges();
                return RedirectToAction("Notes");
            }
            return View(note);
        }


        // action xoá ghi chú
        // Hiển thị xác nhận xóa ghi chú
        [HttpGet]
        public IActionResult DeleteNote(int id)
        {
            var username = Request.Cookies["Username"]; // Lấy username từ cookie
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username); // Tìm user trong database
            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu chưa đăng nhập, chuyển về trang đăng nhập
            }

            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == user.Id); // Tìm ghi chú theo id và đúng user
            if (note == null)
            {
                return NotFound(); // Nếu không tìm thấy ghi chú, trả về lỗi 404
            }

            return View(note); // Truyền ghi chú sang view để xác nhận xóa
        }
        // xử lý xóa ghi chú
        [HttpPost, ActionName("DeleteNote")]
        public IActionResult DeleteNoteConfirmed(int id)
        {
            var username = Request.Cookies["Username"]; // Lấy username từ cookie
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username); // Tìm user trong database
            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu chưa đăng nhập, chuyển về trang đăng nhập
            }

            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == user.Id); // Tìm ghi chú theo id và đúng user
            if (note == null)
            {
                return NotFound(); // Nếu không tìm thấy ghi chú, trả về lỗi 404
            }

            _context.Notes.Remove(note); // Xóa ghi chú khỏi database
            _context.SaveChanges(); // Lưu thay đổi vào database
            return RedirectToAction("Notes"); // Chuyển về trang danh sách ghi chú
        }
        // Hiển thị form sửa ghi chú
        [HttpGet]
        public IActionResult EditNote(int id)
        {
            var username = Request.Cookies["Username"];
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == user.Id);
            if (note == null)
            {
                return NotFound();
            }
            return View(note);
        }

        // Xử lý dữ liệu khi người dùng gửi form sửa
        [HttpPost]
        public IActionResult EditNote(Note note)
        {
            var username = Request.Cookies["Username"];
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var existingNote = _context.Notes.FirstOrDefault(n => n.Id == note.Id && n.UserId == user.Id);
            if (existingNote == null)
            {
                return NotFound();
            }

            existingNote.Title = note.Title;
            existingNote.Content = note.Content;
            existingNote.UpdatedAt = DateTime.Now;

            if (ModelState.IsValid)
            {
                _context.SaveChanges();
                return RedirectToAction("Notes");
            }
            return View(note);
        }

        // tìm kiếm
        public IActionResult SearchNotes(string search)
        {
            var username = Request.Cookies["Username"];
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var notes = _context.Notes
                .Where(n => n.UserId == user.Id &&
                    (n.Title.Contains(search) || n.Content.Contains(search)))
                .ToList();

            return View(notes);
        }
        // logout


    }
}