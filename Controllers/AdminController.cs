using Microsoft.AspNetCore.Mvc;
using qlNoteApp.Data;
using qlNoteApp.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;
using ClosedXML.Excel;
using System.IO;
using X.PagedList; // phân trang
using X.PagedList.Mvc.Core;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace qlNoteApp.Controllers

{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context; // Thêm dòng này

        public AdminController(AppDbContext context) // Thêm constructor này
        {
            _context = context;
        }
        // Action hiển thị trang Index cho admin
        public IActionResult Index()
        {
            var username = Request.Cookies["Username"];
            var role = Request.Cookies["Role"];
            if (string.IsNullOrEmpty(username) || role != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }


        // action ds user + phấn trang
        public IActionResult ListUsers(int? page, string query, string status)
        {
            int pageSize = 10;
            int pageNumber = page ?? 1;

            var users = _context.UserNotes.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                users = users.Where(u => u.Username.Contains(query) || u.Email.Contains(query));
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "active")
                    users = users.Where(u => u.IsActive);
                else if (status == "locked")
                    users = users.Where(u => !u.IsActive);
            }

            int totalUsers = users.Count();
            var pagedUsers = users
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalUsers / pageSize);
            ViewBag.CurrentPage = pageNumber;
            ViewBag.Query = query;
            ViewBag.Status = status;

            return View(pagedUsers);
        }


        // action xoá tk user
        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.UserNotes.Find(id); // Tìm user theo id
            if (user != null)
            {
                _context.UserNotes.Remove(user); // Xóa user khỏi database
                _context.SaveChanges(); // Lưu thay đổi
            }
            return RedirectToAction("ListUsers"); // Quay lại danh sách user
        }

        // action Edit
        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.UserNotes.Find(id); // Tìm user theo id
            if (user == null)
            {
                return NotFound(); // Nếu không tìm thấy user, trả về lỗi 404       
            }
            return View(user); // Truyền dữ liệu user sang View để chỉnh sửa
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(UserNote model)
        {

            var user = _context.UserNotes.Find(model.Id); // Tìm user theo id
            if (user == null) return NotFound();

            // Cập nhật các trường cho phép sửa
            user.Username = model.Username;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;

            _context.SaveChanges(); // Lưu thay đổi vào database
            return RedirectToAction("ListUsers"); // Quay lại danh sách user

        }

        // action CreatedAt
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(UserNote model)
        {
            if (ModelState.IsValid)
            {
                // Gán các giá trị mặc định
                model.JoinDate = DateTime.Now;
                model.IsActive = true; // Tài khoản mặc định là hoạt động
                                       // Nếu có mã hóa mật khẩu, hãy mã hóa ở đây
                _context.UserNotes.Add(model);
                _context.SaveChanges();
                return RedirectToAction("ListUsers");
            }
            return View(model);
        }
        // action tìm kiếm user
        [HttpGet]
        public IActionResult SearchUsers(string query, string status)
        {
            var users = _context.UserNotes.AsQueryable();

            if (!string.IsNullOrEmpty(query))
            {
                users = users.Where(u => u.Username.Contains(query) || u.Email.Contains(query));
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status == "active")
                    users = users.Where(u => u.IsActive);
                else if (status == "locked")
                    users = users.Where(u => !u.IsActive);
            }

            return View("ListUsers", users.ToList());
        }


        // xuất ex
        public IActionResult ExportExcel()
        {
            var users = _context.UserNotes.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Users");
                // Tiêu đề cột
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Tên đăng nhập";
                worksheet.Cell(1, 3).Value = "Email";
                worksheet.Cell(1, 4).Value = "Quyền";
                worksheet.Cell(1, 5).Value = "Ngày tham gia";
                worksheet.Cell(1, 6).Value = "Trạng thái";

                // Dữ liệu
                int row = 2;
                foreach (var user in users)
                {
                    worksheet.Cell(row, 1).Value = user.Id;
                    worksheet.Cell(row, 2).Value = user.Username;
                    worksheet.Cell(row, 3).Value = user.Email;
                    worksheet.Cell(row, 4).Value = user.Role;
                    worksheet.Cell(row, 5).Value = user.JoinDate.ToString("dd/MM/yyyy");
                    worksheet.Cell(row, 6).Value = user.IsActive ? "Hoạt động" : "Đã khóa";
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "DanhSachUser.xlsx");
                }
            }
        }
        // action đổi trạng thái kích hoạt
        [HttpPost]
        public IActionResult ToggleUserStatus(int id)
        {
            var user = _context.UserNotes.Find(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                _context.SaveChanges();
            }
            return RedirectToAction("ListUsers");
        }

        // reset mk
        [HttpPost]
        public IActionResult ResetPassword(int id)
        {
            var user = _context.UserNotes.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                // Đặt lại mật khẩu mới (ví dụ: "123456")
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
                _context.SaveChanges();
                TempData["Message"] = "Đã reset mật khẩu về 123456";
            }
            return RedirectToAction("ListUsers");
        }


        // lấy  list note
        public IActionResult ListNotes()
        {

            // lấy ds ghi chú kèm thông tin user tạo ghi chú
var notes = _context.Notes
    .Include(n => n.User) // lấy luôn thông tin user
    .OrderByDescending(n => n.CreatedAt) // sắp xếp mới nhất lên đầu
    .ToList();

            return View(notes); // truyền danh sách sang view
        }
    }
}