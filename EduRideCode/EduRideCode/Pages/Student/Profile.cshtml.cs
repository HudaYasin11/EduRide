using EduRideCode.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class ProfileModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public ProfileModel(EduRideDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string FullName { get; set; } = "";

        [BindProperty]
        public string RegistrationNumber { get; set; } = "";

        [BindProperty]
        public string PhoneNumber { get; set; } = "";

        [BindProperty]
        public string Address { get; set; } = "";

        [BindProperty]
        public int? RouteId { get; set; }

        [BindProperty]
        public string? CurrentPassword { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty]
        public string? ConfirmNewPassword { get; set; }

        public string Email { get; set; } = "";
        public string UserInitials { get; set; } = "ST";
        public List<EduRideCode.Models.Route> Routes { get; set; } = new();
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadProfileAsync(studentId.Value);
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == studentId.Value);

            if (student == null || student.User == null)
            {
                return RedirectToPage("/Account/Login");
            }

            Routes = await _context.Routes.Where(r => r.Status == "Active").ToListAsync();
            Email = student.User.Email;

            if (string.IsNullOrWhiteSpace(FullName))
            {
                ErrorMessage = "Full name is required.";
                UserInitials = GetInitials(student.Name);
                return Page();
            }

            if (!string.IsNullOrWhiteSpace(PhoneNumber) && (PhoneNumber.Trim().Length != 11 || !PhoneNumber.Trim().All(char.IsDigit)))
            {
                ErrorMessage = "Phone number must be 11 digits (e.g., 03001234567).";
                UserInitials = GetInitials(student.Name);
                return Page();
            }

            if (RouteId.HasValue && RouteId.Value > 0 && !Routes.Any(r => r.RouteId == RouteId.Value))
            {
                ErrorMessage = "Selected route is invalid.";
                UserInitials = GetInitials(student.Name);
                return Page();
            }

            student.Name = FullName.Trim();
            student.RegistrationNumber = RegistrationNumber?.Trim() ?? "";
            student.PhoneNumber = PhoneNumber?.Trim() ?? "";
            student.Address = Address?.Trim() ?? "";
            student.RouteId = RouteId.HasValue && RouteId.Value > 0 ? RouteId.Value : null;

            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("StudentName", student.Name);
            UserInitials = GetInitials(student.Name);

            SuccessMessage = "Profile details updated successfully!";
            return Page();
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == studentId.Value);

            if (student == null || student.User == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Reload profile fields so the top form stays populated after password submit
            await LoadProfileAsync(studentId.Value);

            if (string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword) || string.IsNullOrEmpty(ConfirmNewPassword))
            {
                ErrorMessage = "Please fill in Current Password, New Password, and Confirm New Password.";
                return Page();
            }

            if (NewPassword.Length < 6)
            {
                ErrorMessage = "New password must be at least 6 characters long.";
                return Page();
            }

            if (NewPassword != ConfirmNewPassword)
            {
                ErrorMessage = "New password and Confirm New Password do not match.";
                return Page();
            }

            if (!VerifyPassword(student.User, CurrentPassword))
            {
                ErrorMessage = "Current password is incorrect.";
                return Page();
            }

            var hasher = new PasswordHasher<User>();
            student.User.Password = hasher.HashPassword(student.User, NewPassword);
            await _context.SaveChangesAsync();

            CurrentPassword = "";
            NewPassword = "";
            ConfirmNewPassword = "";
            ModelState.Clear();

            SuccessMessage = "Password changed successfully! Use your new password next time you log in.";
            return Page();
        }

        private async Task LoadProfileAsync(int studentId)
        {
            Routes = await _context.Routes.Where(r => r.Status == "Active").ToListAsync();

            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student != null)
            {
                FullName = student.Name ?? "";
                RegistrationNumber = student.RegistrationNumber ?? "";
                PhoneNumber = student.PhoneNumber ?? "";
                Address = student.Address ?? "";
                RouteId = student.RouteId;
                Email = student.User?.Email ?? "";
                UserInitials = GetInitials(FullName);
            }
        }

        private static string GetInitials(string name) =>
            !string.IsNullOrWhiteSpace(name) && name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "ST";

        private static bool VerifyPassword(User user, string providedPassword)
        {
            if (string.IsNullOrEmpty(user.Password)) return false;

            var hasher = new PasswordHasher<User>();
            try
            {
                var result = hasher.VerifyHashedPassword(user, user.Password, providedPassword);
                return result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
            }
            catch (FormatException)
            {
                byte[] storedBytes = Encoding.UTF8.GetBytes(user.Password);
                byte[] inputBytes = Encoding.UTF8.GetBytes(providedPassword);
                return CryptographicOperations.FixedTimeEquals(storedBytes, inputBytes);
            }
        }
    }
}
