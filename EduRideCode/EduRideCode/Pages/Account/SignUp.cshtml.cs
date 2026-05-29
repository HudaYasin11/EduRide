using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Account
{
    public class SignupModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public SignupModel(EduRideDbContext context)
        {
            _context = context;
        }

        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnPostAsync(
            string fullName, string email, string password, string role,
            string registrationNumber, string phoneNumber, string licenseNumber, int age)
        {
            // Validation
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ErrorMessage = "Please fill all required fields";
                return Page();
            }

            // Check if email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existingUser != null)
            {
                ErrorMessage = "Email already registered. Please login.";
                return Page();
            }

            // Create User
            var user = new EduRideCode.Models.User
            {
                Email = email,
                Password = password,
                Role = role,
                Status = "Pending",  // Admin needs to approve
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create role-specific profile
            if (role == "Student")
            {
                var student = new EduRideCode.Models.Student
                {
                    UserId = user.UserId,
                    Name = fullName,
                    RegistrationNumber = registrationNumber ?? "",
                    PhoneNumber = phoneNumber ?? "",
                    Address = "",
                    RouteId = null,  // ✅ Changed to null (no route assigned yet)
                    CreatedAt = DateTime.Now
                };
                _context.Students.Add(student);
            }
            else if (role == "Driver")
            {
                var driver = new EduRideCode.Models.Driver
                {
                    UserId = user.UserId,
                    Name = fullName,
                    PhoneNumber = phoneNumber ?? "",
                    Address = "",
                    Age = age > 0 ? age : 30,
                    LicenseNumber = licenseNumber ?? "",
                    Salary = 50000,
                    CreatedAt = DateTime.Now,
                    AssignedBusId = null,  // ✅ Changed from 1 to null
                    Status = "Active"
                };
                _context.Drivers.Add(driver);
            }
            else if (role == "Admin")
            {
                var admin = new EduRideCode.Models.Admin
                {
                    UserId = user.UserId,
                    Name = fullName,
                    Designation = "Administrator",
                    CreatedAt = DateTime.Now
                };
                _context.Admins.Add(admin);
            }

            await _context.SaveChangesAsync();
            SuccessMessage = "Account created successfully! Please login.";

            return Page();
        }
    }
}