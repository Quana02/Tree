using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using Tree.Models;
using Microsoft.EntityFrameworkCore; // Cho async
using Microsoft.Extensions.Logging; // Cho logger

namespace Tree.Pages.Authentication
{
    public class LoginModel : PageModel
    {
        private readonly TreeContext _context;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(TreeContext context, ILogger<LoginModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public InputModel? Input { get; set; }

        [BindProperty]
        public bool StaySignedIn { get; set; }

        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập email")]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            public string Password { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || Input == null)
                return Page();

            // Query async từ PostgreSQL
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (user == null)
            {
                ErrorMessage = "Email hoặc mật khẩu không đúng.";
                return Page();
            }

            // Debug
            _logger.LogInformation($"[DEBUG] Email: {user.Email}");
            _logger.LogInformation($"[DEBUG] Stored Hash: {user.Passwordhash}");
            _logger.LogInformation($"[DEBUG] Input Password: {Input.Password}");

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.Passwordhash, Input.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ErrorMessage = "Email hoặc mật khẩu không đúng.";
                return Page();
            }

            // Set session luôn (cho layout)
            HttpContext.Session.SetString("FullName", user.Fullname ?? "");
            HttpContext.Session.SetString("AvatarUrl", "/img/default-avatar.png");
            HttpContext.Session.SetString("Role", user.Role ?? "");

            // Luôn tạo claims (thêm NameIdentifier với Userid)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Userid.ToString()),
                new Claim(ClaimTypes.Name, user.Fullname ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role ?? ""),
                new Claim("IsPersistent", StaySignedIn ? "true" : "false") // thêm dòng này
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // Luôn SignInAsync, nhưng persistent tùy StaySignedIn
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = StaySignedIn
            };

            if (StaySignedIn)
            {
                authProperties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30);
            }

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            // Redirect với check role insensitive (ToLower để tránh case issue)
            string role = user.Role?.ToLower() ?? "";
            _logger.LogInformation($"[DEBUG] Normalized Role: {role} - Redirecting to {(role == "admin" ? "/Admin/Index" : "/Index")}");

            return role == "admin"
                ? RedirectToPage("/Admin/Index")
                : RedirectToPage("/Index");
        }
    }
}