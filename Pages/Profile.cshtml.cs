using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Tree.Models;
using Microsoft.EntityFrameworkCore;

namespace Tree.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly TreeContext _context;

        public ProfileModel(TreeContext context)
        {
            _context = context;
        }

        public User? UserData { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return RedirectToPage("/Authentication/Login");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Userid.ToString() == userIdClaim);
            if (user == null)
            {
                return RedirectToPage("/Authentication/Login");
            }

            UserData = user;
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync(string FullName, string Email, string? NewPassword)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                TempData["ErrorMessage"] = "Phiên đăng nhập hết hạn.";
                return RedirectToPage("/Authentication/Login");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Userid.ToString() == userIdClaim);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng.";
                return RedirectToPage();
            }

            user.Fullname = FullName;
            user.Email = Email;

            if (!string.IsNullOrWhiteSpace(NewPassword))
            {
                var hasher = new PasswordHasher<User>();
                user.Passwordhash = hasher.HashPassword(user, NewPassword);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";

                // Cập nhật session
                HttpContext.Session.SetString("FullName", user.Fullname ?? "");
            }
            catch
            {
                TempData["ErrorMessage"] = "Lỗi khi cập nhật thông tin.";
            }

            return RedirectToPage();
        }
    }
}
