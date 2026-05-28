using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public LoginModel(EduRideDbContext context)
        {
            _context = context;
        }

        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        public void OnGet()
        {
            if (TempData["SuccessMessage"] != null)
            {
                SuccessMessage = TempData["SuccessMessage"].ToString();
            }
        }


        public async Task<IActionResult> OnPostAsync(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ErrorMessage = "Please enter email and password";
                return Page();
            }

            // Find user by email and password
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ErrorMessage = "Invalid email or password";
                return Page();
            }

            // Store basic user info in session
            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);

            // For Driver role - VERIFY driver exists in Drivers table
            if (user.Role == "Driver")
            {
                var driver = await _context.Drivers
                    .FirstOrDefaultAsync(d => d.UserId == user.UserId);

                if (driver == null)
                {
                    ErrorMessage = "Driver profile not found. Please contact admin.";
                    return Page();
                }

                HttpContext.Session.SetInt32("DriverId", driver.DriverId);
                HttpContext.Session.SetString("DriverName", driver.Name);
                return RedirectToPage("/Driver/Dashboard");
            }
            // For Student role - VERIFY student exists in Students table
            else if (user.Role == "Student")
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.UserId == user.UserId);

                if (student == null)
                {
                    ErrorMessage = "Student profile not found. Please contact admin.";
                    return Page();
                }

                HttpContext.Session.SetInt32("StudentId", student.StudentId);
                HttpContext.Session.SetString("StudentName", student.Name);
                return RedirectToPage("/Student/Dashboard");
            }
            // For Admin role - VERIFY admin exists in Admins table
            else if (user.Role == "Admin")
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.UserId == user.UserId);

                if (admin == null)
                {
                    ErrorMessage = "Admin profile not found. Please contact admin.";
                    return Page();
                }

                HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                HttpContext.Session.SetString("AdminName", admin.Name);
                return RedirectToPage("/Admin/Dashboard");
            }

            return RedirectToPage("/Index");
        }
    }
}