using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Tree.Models;

namespace Tree.Pages.Authentication
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly TreeContext _context;

        public ForgotPasswordModel(TreeContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? Message { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = _context.Users.FirstOrDefault(u => u.Email == Input.Email);
            if (user == null)
            {
                Message = "Không tìm thấy tài khoản với email này.";
                return Page();
            }

            // (Ở đây bạn có thể thêm logic gửi email reset password)
            Message = "Liên kết đặt lại mật khẩu đã được gửi đến email của bạn (giả lập).";
            return Page();
        }
    }
}
