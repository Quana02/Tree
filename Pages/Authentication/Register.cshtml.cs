using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Tree.Models;

namespace Tree.Pages.Authentication
{
    public class RegisterModel : PageModel
    {
        private readonly TreeContext _context;
        private readonly PasswordHasher<User> _hasher = new();

        public RegisterModel(TreeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? Message { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập họ tên")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
            [Compare("Password", ErrorMessage = "Mật khẩu không khớp")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            // Kiểm tra email trùng
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == Input.Email);
            if (existingUser != null)
            {
                Message = "Email này đã được sử dụng.";
                return Page();
            }

            // Hash mật khẩu
            var hashedPassword = _hasher.HashPassword(null, Input.Password);

            var newUser = new User
            {
                Fullname = Input.FullName,
                Email = Input.Email,
                Passwordhash = hashedPassword,
                Role = "enduser",
                Createdat = DateTime.Now
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            TempData["RegisterSuccess"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToPage("/Authentication/Login");
        }
    }
}
