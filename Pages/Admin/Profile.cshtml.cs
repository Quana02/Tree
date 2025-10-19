using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Tree.Models;
using System.Security.Claims;

namespace Tree.Pages.Admin
{
    public class ProfileModel : PageModel
    {
        private readonly TreeContext _context;

        public ProfileModel(TreeContext context)
        {
            _context = context;
        }

        // ✅ Thuộc tính để binding form
        [BindProperty]
        public ChangePasswordInput ChangePasswordModel { get; set; } = new();

        public string? Message { get; set; }

        public IActionResult OnGet()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value
                       ?? HttpContext.Session.GetString("UserRole");

            if (role != "admin")
                return RedirectToPage("/Authentication/Login");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                Message = "Không tìm thấy người dùng.";
                return Page();
            }

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.Passwordhash, ChangePasswordModel.CurrentPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                Message = "Mật khẩu hiện tại không đúng.";
                return Page();
            }

            if (ChangePasswordModel.NewPassword != ChangePasswordModel.ConfirmPassword)
            {
                Message = "Mật khẩu mới không khớp.";
                return Page();
            }

            user.Passwordhash = hasher.HashPassword(user, ChangePasswordModel.NewPassword);
            await _context.SaveChangesAsync();

            Message = "Đổi mật khẩu thành công.";
            return Page();
        }

        public async Task<IActionResult> OnPostEditNameAsync(string NewName)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null || string.IsNullOrWhiteSpace(NewName))
            {
                Message = "Không thể cập nhật tên.";
                return Page();
            }

            user.Fullname = NewName;
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", NewName);
            Message = "Cập nhật tên thành công.";
            return RedirectToPage(); // reload để cập nhật giao diện
        }

        // ✅ Đổi tên lớp con để tránh trùng với thuộc tính
        public class ChangePasswordInput
        {
            [Required]
            public string CurrentPassword { get; set; } = string.Empty;

            [Required]
            public string NewPassword { get; set; } = string.Empty;

            [Required]
            public string ConfirmPassword { get; set; } = string.Empty;
        }
    }

}
