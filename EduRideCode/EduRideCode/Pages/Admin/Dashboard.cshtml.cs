using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class AdminDashboardModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public AdminDashboardModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Statistics properties
        public int TotalBuses { get; set; }
        public int TotalRoutes { get; set; }
        public int ActiveDrivers { get; set; }
        public int PendingComplaints { get; set; }
        public string AdminName { get; set; } = "";

        public async Task<IActionResult> OnGetAsync()
        {
            // Check if admin is logged in
            var adminId = HttpContext.Session.GetInt32("AdminId");
            AdminName = HttpContext.Session.GetString("AdminName") ?? "Admin";

            if (adminId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Load real data from database
            TotalBuses = await _context.Buses.CountAsync();
            TotalRoutes = await _context.Routes.Where(r => r.Status == "Active").CountAsync();
            ActiveDrivers = await _context.Drivers.Where(d => d.Status == "Active").CountAsync();
            PendingComplaints = await _context.Complaints.Where(c => c.Status == "Pending").CountAsync();

            return Page();
        }
    }
}