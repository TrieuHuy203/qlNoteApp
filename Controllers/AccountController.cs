using Microsoft.AspNetCore.Mvc;
using qlNoteApp.Data;
using qlNoteApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace qlNoteApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        //  ds tk in DB

        // action đăng ký tk
        // hiển thị form đăng ký
        [HttpGet]
        public IActionResult Register()
        {
            return View();

        }
        // xử lý form đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserNote user)
        {
            if (ModelState.IsValid)
            {
                // Mã hóa mật khẩu
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

                user.JoinDate = DateTime.Now;
                user.IsActive = true;
                _context.UserNotes.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return View(user);
        }


        // action đăng nhập
        // hiển thị form đăng nhập
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        // xử lý đăng nhập

        [HttpPost]


        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);

            // Kiểm tra user tồn tại và mật khẩu đúng bằng BCrypt
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                // Kiểm tra trạng thái tài khoản
                if (!user.IsActive)
                {
                    ViewBag.Error = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ admin!";
                    return View();
                }

                // Lưu thông tin vào Cookie
                Response.Cookies.Append("Username", user.Username, new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.Now.AddDays(7) });
                Response.Cookies.Append("Role", user.Role, new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.Now.AddDays(7) });

                // Kiểm tra role và chuyển hướng
                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "User");
                }
            }

            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }
        public IActionResult Logout()
        {
            Response.Cookies.Delete("Username");
            Response.Cookies.Delete("Role");
            return RedirectToAction("Login");
        }

        // action đổi mật khẩu
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        // xử lý đổi mật khẩu
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordModel model)
        {
            var username = Request.Cookies["Username"];
            var user = _context.UserNotes.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            // Kiểm tra mật khẩu cũ bằng BCrypt
            if (!BCrypt.Net.BCrypt.Verify(model.OldPassword, user.PasswordHash))
            {
                ModelState.AddModelError("", "Mật khẩu cũ không đúng!");
                return View(model);
            }

            // Kiểm tra mật khẩu mới và xác nhận
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu mới và xác nhận không khớp!");
                return View(model);
            }

            // Cập nhật mật khẩu mới (mã hóa)
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            _context.SaveChanges();

            ViewBag.Message = "Đổi mật khẩu thành công!";
            return View();
        }

        // action quên mk
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
[HttpPost]
public IActionResult ForgotPassword(string email)
{
    var user = _context.UserNotes.FirstOrDefault(u => u.Email == email);
    if (user == null)
    {
        ViewBag.Error = "Không tìm thấy tài khoản với email này!";
        return View();
    }

    // Đặt lại mật khẩu mới (ví dụ: "123456")
    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
    _context.SaveChanges();

    ViewBag.Message = "Mật khẩu đã được đặt lại về 123456. Vui lòng đăng nhập và đổi mật khẩu!";
    return View();
}


    }
}