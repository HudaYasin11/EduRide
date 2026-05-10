using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideGUI.Pages
{
    public class IndexModel : PageModel
    {
        public string UserName { get; set; } = "Admin User";
        public string UserInitials { get; set; } = "AD";
        public int ActiveBuses { get; set; } = 24;
        public int ActiveRoutes { get; set; } = 18;
        public int TodayRiders { get; set; } = 1284;
        public decimal OnTimeRate { get; set; } = 98.5m;
        public string OccupancyData { get; set; } = "[65, 72, 78, 82, 88, 45, 30]";
        public string RouteLabels { get; set; } = "['Route A', 'Route B', 'Route C', 'Route D']";
        public string ChartData { get; set; } = "[35, 28, 22, 15]";  // Renamed from RouteData to avoid conflict

        public void OnGet()
        {
            // All properties already have default values
        }
    }
}