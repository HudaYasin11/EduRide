using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public LoginModel(EduRideDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            // Clear any existing session
            HttpContext.Session.Clear();
            Console.WriteLine("=== LOGIN PAGE LOADED ===");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine($"=== LOGIN ATTEMPT ===");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Password: {Password}");

            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter email and password";
                Console.WriteLine("Validation failed: Empty fields");
                return Page();
            }

            // Find user
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == Email && u.Password == Password);

            if (user == null)
            {
                ErrorMessage = "Invalid email or password";
                Console.WriteLine($"User not found: {Email}");
                return Page();
            }

            Console.WriteLine($"User found: ID={user.UserId}, Role={user.Role}, Status={user.Status}");

            // Check approval
            if (user.Status != "Approved")
            {
                ErrorMessage = "Account pending approval. Please wait.";
                Console.WriteLine($"Account not approved: Status={user.Status}");
                return Page();
            }

            // Set session
            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);

            Console.WriteLine($"Session set - Role: {user.Role}");

            // Redirect based on role
            if (user.Role == "Student")
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == user.UserId);
                if (student != null)
                {
                    HttpContext.Session.SetInt32("StudentId", student.StudentId);
                    HttpContext.Session.SetString("StudentName", student.Name);
                    Console.WriteLine($"Student found: ID={student.StudentId}, Name={student.Name}");
                }
                else
                {
                    Console.WriteLine($"WARNING: No student record found for UserId={user.UserId}");
                }

                Console.WriteLine("Redirecting to /Student/Dashboard");
                return RedirectToPage("/Student/Dashboard");
            }
            else if (user.Role == "Driver")
            {
                var driver = await _context.Drivers.FirstOrDefaultAsync(d => d.UserId == user.UserId);
                if (driver != null)
                {
                    HttpContext.Session.SetInt32("DriverId", driver.DriverId);
                    HttpContext.Session.SetString("DriverName", driver.Name);
                    Console.WriteLine($"Driver found: ID={driver.DriverId}, Name={driver.Name}");
                }
                Console.WriteLine("Redirecting to /Driver/Dashboard");
                return RedirectToPage("/Driver/Dashboard");
            }
            else if (user.Role == "Admin")
            {
                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.UserId == user.UserId);
                if (admin != null)
                {
                    HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                    HttpContext.Session.SetString("AdminName", admin.Name);
                    Console.WriteLine($"Admin found: ID={admin.AdminId}, Name={admin.Name}");
                }
                Console.WriteLine("Redirecting to /Admin/Dashboard");
                return RedirectToPage("/Admin/Dashboard");
            }

            Console.WriteLine("No role matched - redirecting to Index");
            return RedirectToPage("/Index");
        }
    }
}