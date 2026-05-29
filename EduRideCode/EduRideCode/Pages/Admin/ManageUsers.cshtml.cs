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
        public List<Bus> AvailableBuses { get; set; } = new List<Bus>();
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            if (_adminEmail != "admin@eduride.com")
            {
                ErrorMessage = "You do not have permission to access this page. Only the Main Administrator can manage user approvals.";
                return Page();
            }

            await LoadData();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (_adminEmail != "admin@eduride.com")
            {
                ErrorMessage = "You do not have permission to access this page.";
                return Page();
            }

            // DEBUG: Print all form values
            Console.WriteLine("=== FORM VALUES RECEIVED ===");
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"{key}: {Request.Form[key]}");
            }

            string action = Request.Form["action"];
            int userId = int.Parse(Request.Form["UserId"]);
            int? assignedBusId = null;

            // Check specifically for AssignedBusId
            if (Request.Form.ContainsKey("AssignedBusId"))
            {
                string busIdValue = Request.Form["AssignedBusId"].ToString();
                Console.WriteLine($"AssignedBusId raw value: '{busIdValue}'");

                if (!string.IsNullOrEmpty(busIdValue))
                {
                    assignedBusId = int.Parse(busIdValue);
                    Console.WriteLine($"Parsed AssignedBusId: {assignedBusId}");
                }
                else
                {
                    Console.WriteLine("AssignedBusId is empty!");
                }
            }
            else
            {
                Console.WriteLine("AssignedBusId key NOT found in form!");
            }

            if (action == "approve")
            {
                await ApproveUser(userId, assignedBusId);
            }
            else if (action == "reject")
            {
                await RejectUser(userId);
            }

            await LoadData();
            return Page();
        }
        private async Task ApproveUser(int userId, int? assignedBusId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Status = "Approved";
                user.ApprovedAt = DateTime.Now;

                if (user.Role == "Student")
                {
                    var student = new EduRideCode.Models.Student
                    {
                        UserId = user.UserId,
                        Name = "Pending Name",
                        RegistrationNumber = "PENDING",
                        PhoneNumber = "",
                        Address = "",
                        RouteId = 1,
                        CreatedAt = DateTime.Now
                    };
                    _context.Students.Add(student);
                }
                else if (user.Role == "Driver")
                {
                    if (!assignedBusId.HasValue || assignedBusId.Value == 0)
                    {
                        ErrorMessage = "Please select a bus for this driver before approving.";
                        return;
                    }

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
                        AssignedBusId = assignedBusId.Value,
                        Status = "Active"
                    };
                    _context.Drivers.Add(driver);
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

        private async Task LoadData()
        {
            PendingUsers = await _context.Users
                .Where(u => u.Status == "Pending" && u.Role != "Admin")
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();

            AllUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            AvailableBuses = await _context.Buses
                .Where(b => b.Status == "Active")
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