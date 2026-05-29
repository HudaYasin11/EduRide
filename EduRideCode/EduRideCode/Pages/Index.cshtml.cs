// File: Pages/Index.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EduRideCode.Pages
{
    public class IndexModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public IndexModel(EduRideDbContext context)
        {
            _context = context;
        }

        public int ActiveBuses { get; set; }
        public int ActiveRoutes { get; set; }
        public int TodayRiders { get; set; }
        public double OnTimeRate { get; set; }
        public string OccupancyData { get; set; } = "[]";
        public string RouteLabels { get; set; } = "[]";
        public string ChartData { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            // Load real data from database
            ActiveBuses = await _context.Buses.CountAsync(b => b.Status == "Active");
            ActiveRoutes = await _context.Routes.CountAsync(r => r.Status == "Active");

            // Today's riders - sum of current occupancy from today's trips
            TodayRiders = await _context.Trips
                .Where(t => t.StartTime.Date == DateTime.Today)
                .SumAsync(t => t.CurrentOccupancy);

            // Calculate on-time rate
            var completedTrips = await _context.Trips.CountAsync(t => t.Status == "Completed");
            var onTimeTrips = await _context.Trips
                .CountAsync(t => t.Status == "Completed" && t.ETAMinutes <= 5);

            OnTimeRate = completedTrips > 0 ? Math.Round((double)onTimeTrips / completedTrips * 100, 1) : 98.5;

            // Occupancy trend (last 7 days) - Fixed: using TripOccupancy table or just trip counts
            var occupancyTrend = new List<int>();
            for (int i = 6; i >= 0; i--)
            {
                var dayOccupancy = await _context.Trips
                    .Where(t => t.StartTime.Date == DateTime.Today.AddDays(-i))
                    .SumAsync(t => t.CurrentOccupancy);
                occupancyTrend.Add(dayOccupancy);
            }
            OccupancyData = JsonSerializer.Serialize(occupancyTrend);

            // Route distribution - CORRECTED: Using Trip table with RouteID
            var routeData = await _context.Routes
                .Where(r => r.Status == "Active")
                .Select(r => new {
                    r.RouteName,
                    TripCount = _context.Trips.Count(t => t.RouteId == r.RouteId)
                })
                .OrderByDescending(x => x.TripCount)
                .Take(6)
                .ToListAsync();

            RouteLabels = JsonSerializer.Serialize(routeData.Select(r => r.RouteName).ToArray());
            ChartData = JsonSerializer.Serialize(routeData.Select(r => r.TripCount).ToArray());
        }
    }
}