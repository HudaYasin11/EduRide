using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace EduRideGUI.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string Role { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter email and password";
                return Page();
            }

            // Demo validation - replace with database check later
            if (Role == "student" && Email == "student@uet.edu.pk" && Password == "123")
            {
                // Store session values
                HttpContext.Session.SetString("UserEmail", Email);
                HttpContext.Session.SetString("UserRole", "student");
                HttpContext.Session.SetString("UserName", "Student User");

                return RedirectToPage("/StudentDashboard");
            }
            else if (Role == "driver" && Email == "driver@uet.edu.pk" && Password == "123")
            {
                HttpContext.Session.SetString("UserEmail", Email);
                HttpContext.Session.SetString("UserRole", "driver");
                HttpContext.Session.SetString("UserName", "Driver User");

                return RedirectToPage("/DriverDashboard");
            }
            else if (Role == "admin" && Email == "admin@uet.edu.pk" && Password == "123")
            {
                HttpContext.Session.SetString("UserEmail", Email);
                HttpContext.Session.SetString("UserRole", "admin");
                HttpContext.Session.SetString("UserName", "Admin User");

                return RedirectToPage("/AdminDashboard");
            }
            else
            {
                ErrorMessage = "Invalid email, password, or role";
                return Page();
            }
        }
    }
}