using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly int _adminId;
        private readonly string _adminEmail;

        public ManageUsersModel(EduRideDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _adminId = httpContextAccessor.HttpContext.Session.GetInt32("AdminId") ?? 0;
            _adminEmail = httpContextAccessor.HttpContext.Session.GetString("UserEmail") ?? "";
        }

        public List<User> PendingUsers { get; set; } = new List<User>();
        public List<User> AllUsers { get; set; } = new List<User>();
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? approveId, int? rejectId)
        {
            if (_adminEmail != "admin@eduride.com")
            {
                ErrorMessage = "You do not have permission to access this page. Only the Main Administrator can manage user approvals.";
                return Page();
            }

            if (approveId.HasValue)
            {
                await ApproveUser(approveId.Value);
            }

            if (rejectId.HasValue)
            {
                await RejectUser(rejectId.Value);
            }

            await LoadUsers();
            return Page();
        }

        private async Task ApproveUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Status = "Approved";
                user.ApprovedAt = DateTime.Now;

                // Create profile based on role
                if (user.Role == "Student")
                {
                    var student = new EduRideCode.Models.Student
                    {
                        UserId = user.UserId,
                        Name = "Pending Name",
                        RegistrationNumber = "PENDING",
                        PhoneNumber = "",
                        Address = "",
                        RouteId = null,
                        CreatedAt = DateTime.Now
                    };
                    _context.Students.Add(student);
                }
                else if (user.Role == "Driver")
                {
                    var driver = new EduRideCode.Models.Driver
                    {
                        UserId = user.UserId,
                        Name = "Pending Name",
                        PhoneNumber = "",
                        Address = "",
                        Age = 0,
                        LicenseNumber = "PENDING",
                        Salary = 0,
                        CreatedAt = DateTime.Now,
                        AssignedBusId = null,
                        Status = "Active"
                    };
                    _context.Drivers.Add(driver);
                }
                else if (user.Role == "Admin")
                {
                    var admin = new EduRideCode.Models.Admin
                    {
                        UserId = user.UserId,
                        Name = "Pending Admin",
                        Designation = "Sub-Administrator",
                        CreatedAt = DateTime.Now
                    };
                    _context.Admins.Add(admin);
                }

                await _context.SaveChangesAsync();
                SuccessMessage = $"User {user.Email} has been approved.";
            }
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
            // Show ALL pending users EXCEPT the core admin (admin@eduride.com)
            PendingUsers = await _context.Users
                .Where(u => u.Status == "Pending" && u.Email != "admin@eduride.com")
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