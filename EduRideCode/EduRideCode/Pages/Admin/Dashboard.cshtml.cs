using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Admin
{
    public class AdminDashboardModel : PageModel
    {
        public string AdminName { get; set; } = "Admin User";
        public string AdminInitials { get; set; } = "AD";
        public int TotalBuses { get; set; } = 24;
        public int TotalRoutes { get; set; } = 18;
        public int TotalDrivers { get; set; } = 12;
        public int PendingComplaints { get; set; } = 5;

        public void OnGet()
        {
        }
    
    }
}
