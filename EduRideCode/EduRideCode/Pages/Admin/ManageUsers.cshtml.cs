using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        private const string MainAdminEmail = "admin@eduride.com";
        private readonly EduRideDbContext _context;

        public ManageUsersModel(EduRideDbContext context)
        {
            _context = context;
        }

        public List<User> PendingUsers { get; set; } = new List<User>();
        public List<User> AllUsers { get; set; } = new List<User>();
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        private bool IsMainAdmin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var email = HttpContext.Session.GetString("UserEmail");
            return role == "Admin" && string.Equals(email, MainAdminEmail, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (!IsMainAdmin())
            {
                ErrorMessage = "You do not have permission to access this page. Only the Main Administrator can manage user approvals.";
                return Page();
            }

            await LoadUsers();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int approveId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (!IsMainAdmin())
            {
                ErrorMessage = "You do not have permission to perform this action.";
                return Page();
            }

            await ApproveUser(approveId);
            await LoadUsers();
            return Page();
        }

        public async Task<IActionResult> OnPostRejectAsync(int rejectId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (!IsMainAdmin())
            {
                ErrorMessage = "You do not have permission to perform this action.";
                return Page();
            }

            await RejectUser(rejectId);
            await LoadUsers();
            return Page();
        }

        private async Task ApproveUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            int? adminId = HttpContext.Session.GetInt32("AdminId");
            user.Status = "Approved";
            user.ApprovedAt = DateTime.Now;
            user.ApprovedByAdminId = adminId;

            // Only create a profile row if SignUp did not already create one
            if (user.Role == "Student" && !await _context.Students.AnyAsync(s => s.UserId == user.UserId))
            {
                _context.Students.Add(new EduRideCode.Models.Student
                {
                    UserId = user.UserId,
                    Name = "Pending Name",
                    RegistrationNumber = "PENDING",
                    PhoneNumber = "",
                    Address = "",
                    RouteId = null,
                    CreatedAt = DateTime.Now
                });
            }
            else if (user.Role == "Driver" && !await _context.Drivers.AnyAsync(d => d.UserId == user.UserId))
            {
                _context.Drivers.Add(new EduRideCode.Models.Driver
                {
                    UserId = user.UserId,
                    Name = "Pending Name",
                    PhoneNumber = "",
                    Address = "",
                    Age = 30,
                    LicenseNumber = "PENDING",
                    Salary = 0,
                    CreatedAt = DateTime.Now,
                    AssignedBusId = null,
                    Status = "Active"
                });
            }
            else if (user.Role == "Admin" && !await _context.Admins.AnyAsync(a => a.UserId == user.UserId))
            {
                _context.Admins.Add(new EduRideCode.Models.Admin
                {
                    UserId = user.UserId,
                    Name = "Pending Admin",
                    Designation = "Sub-Administrator",
                    CreatedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            SuccessMessage = $"User {user.Email} has been approved.";
        }

        private async Task RejectUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null && user.Status == "Pending")
            {
                user.Status = "Rejected";
                await _context.SaveChangesAsync();
                SuccessMessage = $"User {user.Email} has been rejected.";
            }
        }

        private async Task LoadUsers()
        {
            // Show ALL pending users EXCEPT the core admin
            PendingUsers = await _context.Users
                .Where(u => u.Status == "Pending" && u.Email != MainAdminEmail)
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();

            AllUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public string GetUserName(int userId, string role)
        {
            if (role == "Student")
            {
                var student = _context.Students.FirstOrDefault(s => s.UserId == userId);
                return student?.Name ?? "N/A";
            }
            else if (role == "Driver")
            {
                var driver = _context.Drivers.FirstOrDefault(d => d.UserId == userId);
                return driver?.Name ?? "N/A";
            }
            else if (role == "Admin")
            {
                var admin = _context.Admins.FirstOrDefault(a => a.UserId == userId);
                return admin?.Name ?? "N/A";
            }
            return "N/A";
        }
    }
}