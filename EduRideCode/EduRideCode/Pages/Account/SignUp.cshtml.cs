using EduRideCode.BL;
using EduRideCode.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Account
{
    public class SignupModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly Validator _validator;

        public SignupModel(EduRideDbContext context, Validator validator)
        {
            _context = context;
            _validator = validator;
        }

        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnPostAsync(
            string fullName, string email, string password, string role,
            string registrationNumber, string phoneNumber, string licenseNumber, int age)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please fill all required fields";
                return Page();
            }

            if (password.Length < 6)
            {
                ErrorMessage = "Password must be at least 6 characters long";
                return Page();
            }

            if (role != "Student" && role != "Driver" && role != "Admin")
            {
                ErrorMessage = "Please select a valid role";
                return Page();
            }

            string normalizedEmail = email.Trim().ToLowerInvariant();

            if (!_validator.isValidEmail(normalizedEmail))
            {
                ErrorMessage = "Please enter a valid email address";
                return Page();
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber) && !_validator.isValidPhoneNumber(phoneNumber.Trim()))
            {
                ErrorMessage = "Phone number must be 11 digits";
                return Page();
            }

            if (role == "Student" && !string.IsNullOrWhiteSpace(registrationNumber) && !_validator.isValidRegistrationNumber(registrationNumber.Trim()))
            {
                ErrorMessage = "Registration number must be 5-20 characters";
                return Page();
            }

            if (role == "Driver")
            {
                if (!string.IsNullOrWhiteSpace(licenseNumber) && !_validator.isValidLicenseNumber(licenseNumber.Trim()))
                {
                    ErrorMessage = "License number must be 5-20 characters";
                    return Page();
                }

                if (age > 0 && !_validator.isValidDriverAge(age))
                {
                    ErrorMessage = "Driver age must be between 21 and 60";
                    return Page();
                }
            }

            // Check if email already exists (case-insensitive)
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
            if (existingUser != null)
            {
                ErrorMessage = "Email already registered. Please login.";
                return Page();
            }

            // Create User with hashed password
            var hasher = new PasswordHasher<User>();
            var user = new EduRideCode.Models.User
            {
                Email = normalizedEmail,
                Role = role,
                Status = "Pending",  // Admin needs to approve
                CreatedAt = DateTime.Now
            };
            user.Password = hasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Create role-specific profile
            if (role == "Student")
            {
                var student = new EduRideCode.Models.Student
                {
                    UserId = user.UserId,
                    Name = fullName.Trim(),
                    RegistrationNumber = registrationNumber?.Trim() ?? "",
                    PhoneNumber = phoneNumber?.Trim() ?? "",
                    Address = "",
                    RouteId = null,
                    CreatedAt = DateTime.Now
                };
                _context.Students.Add(student);
            }
            else if (role == "Driver")
            {
                var driver = new EduRideCode.Models.Driver
                {
                    UserId = user.UserId,
                    Name = fullName.Trim(),
                    PhoneNumber = phoneNumber?.Trim() ?? "",
                    Address = "",
                    Age = age > 0 ? age : 30,
                    LicenseNumber = licenseNumber?.Trim() ?? "",
                    Salary = 50000,
                    CreatedAt = DateTime.Now,
                    AssignedBusId = null,
                    Status = "Active"
                };
                _context.Drivers.Add(driver);
            }
            else if (role == "Admin")
            {
                var admin = new EduRideCode.Models.Admin
                {
                    UserId = user.UserId,
                    Name = fullName.Trim(),
                    Designation = "Sub-Administrator",
                    CreatedAt = DateTime.Now
                };
                _context.Admins.Add(admin);
            }

            await _context.SaveChangesAsync();
            SuccessMessage = "Account created successfully! Please wait for admin approval before logging in.";

            return Page();
        }
    }
}