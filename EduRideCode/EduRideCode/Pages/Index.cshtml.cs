using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace EduRideGUI.Pages
{
    public class StudentDashboardModel : PageModel
    {
        public string UserName { get; set; }
        public string UserInitials { get; set; }
        public int ActiveBuses { get; set; }
        public int ActiveRoutes { get; set; }
        public int TodayRiders { get; set; }
        public double OnTimeRate { get; set; }
        public string OccupancyData { get; set; }
        public string RouteLabels { get; set; }
        public string ChartData { get; set; }

        public void OnGet(string userName, string userInitials)
        {
            // Get user info from URL query string
            UserName = string.IsNullOrEmpty(userName) ? "Student User" : userName;
            UserInitials = string.IsNullOrEmpty(userInitials) ? "SU" : userInitials;

            ActiveBuses = 24;
            ActiveRoutes = 18;
            TodayRiders = 1284;
            OnTimeRate = 98.5;

            OccupancyData = JsonSerializer.Serialize(new[] { 65, 72, 78, 82, 88, 45, 30 });
            RouteLabels = JsonSerializer.Serialize(new[] { "Route A", "Route B", "Route C", "Route D" });
            ChartData = JsonSerializer.Serialize(new[] { 35, 28, 22, 15 });
        }
    }
}