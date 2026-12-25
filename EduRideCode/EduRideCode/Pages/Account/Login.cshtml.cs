using EduRideCode.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EduRideCode.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        public LoginModel(EduRideDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            // Clear any existing session
            HttpContext.Session.Clear();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter email and password";
                return Page();
            }

            string normalizedEmail = Email.Trim().ToLowerInvariant();

            // Find user by email (case-insensitive for TiDB utf8mb4_bin collation)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

            if (user == null || !VerifyPassword(user, Password, out bool needsUpgrade))
            {
                ErrorMessage = "Invalid email or password";
                return Page();
            }

            // Upgrade legacy plaintext password to hashed password on successful login
            if (needsUpgrade)
            {
                var hasher = new PasswordHasher<User>();
                user.Password = hasher.HashPassword(user, Password);
                await _context.SaveChangesAsync();
            }

            // Check approval
            if (user.Status != "Approved")
            {
                ErrorMessage = user.Status == "Rejected"
                    ? "Your account request was rejected. Please contact the administrator."
                    : "Account pending approval. Please wait for an administrator to approve your request.";
                return Page();
            }

            // Set session (store UserId as Int32 to match Dashboard pages)
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);

            // Redirect based on role
            if (user.Role == "Student")
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.UserId);
                if (student != null)
                {
                    HttpContext.Session.SetInt32("StudentId", student.StudentId);
                    HttpContext.Session.SetString("StudentName", student.Name);
                }
                return RedirectToPage("/Student/Dashboard");
            }
            else if (user.Role == "Driver")
            {
                var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                if (driver != null)
                {
                    HttpContext.Session.SetInt32("DriverId", driver.DriverId);
                    HttpContext.Session.SetString("DriverName", driver.Name);
                }
                return RedirectToPage("/Driver/Dashboard");
            }
            else if (user.Role == "Admin")
            {
                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.UserId == user.UserId);
                if (admin != null)
                {
                    HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                    HttpContext.Session.SetString("AdminName", admin.Name);
                }
                return RedirectToPage("/Admin/Dashboard");
            }

            return RedirectToPage("/Index");
        }

        private static bool VerifyPassword(User user, string providedPassword, out bool needsUpgrade)
        {
            needsUpgrade = false;
            if (string.IsNullOrEmpty(user.Password))
            {
                return false;
            }

            var hasher = new PasswordHasher<User>();
            try
            {
                var result = hasher.VerifyHashedPassword(user, user.Password, providedPassword);
                if (result == PasswordVerificationResult.Success)
                {
                    return true;
                }
                if (result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    needsUpgrade = true;
                    return true;
                }
                return false;
            }
            catch (FormatException)
            {
                // Legacy plaintext password stored before hashing was introduced
                byte[] storedBytes = Encoding.UTF8.GetBytes(user.Password);
                byte[] inputBytes = Encoding.UTF8.GetBytes(providedPassword);
                bool matches = CryptographicOperations.FixedTimeEquals(storedBytes, inputBytes);
                needsUpgrade = matches;
                return matches;
            }
        }
    }
}