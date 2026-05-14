using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;

namespace EduRideCode.Pages.Admin
{
    public class AnalyticsModel : PageModel
    {
        // Date range
        public string StartDate { get; set; } = "";
        public string EndDate { get; set; } = "";

        // Summary stats
        public int TotalBuses { get; set; }
        public int TotalRoutes { get; set; }
        public int TotalRiders { get; set; }
        public int OnTimeRate { get; set; }

        // Additional stats
        public int AvgOccupancy { get; set; }
        public string PeakHour { get; set; } = "";
        public string MostActiveRoute { get; set; } = "";
        public int MostActiveRouteRiders { get; set; }
        public int ComplaintResolution { get; set; }

        // Chart data
        public List<string> OccupancyLabels { get; set; } = new();
        public List<int> OccupancyData { get; set; } = new();

        public List<string> RouteLabels { get; set; } = new();
        public List<int> RouteDistributionData { get; set; } = new();

        public List<string> BusLabels { get; set; } = new();
        public List<int> BusOccupancyData { get; set; } = new();

        public List<string> WeekLabels { get; set; } = new();
        public List<int> WeekRidershipData { get; set; } = new();
        public List<int> WeekOnTimeData { get; set; } = new();

        public void OnGet(string startDate, string endDate)
        {
            // Set date range
            StartDate = string.IsNullOrEmpty(startDate) ? DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") : startDate;
            EndDate = string.IsNullOrEmpty(endDate) ? DateTime.Now.ToString("yyyy-MM-dd") : endDate;

            LoadSummaryStats();
            LoadChartData();
        }

        private void LoadSummaryStats()
        {
            TotalBuses = 24;
            TotalRoutes = 18;
            TotalRiders = 15420;
            OnTimeRate = 96;

            AvgOccupancy = 72;
            PeakHour = "8:00 AM - 9:00 AM";
            MostActiveRoute = "Route A";
            MostActiveRouteRiders = 850;
            ComplaintResolution = 94;
        }

        private void LoadChartData()
        {
            OccupancyLabels = new List<string> { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            OccupancyData = new List<int> { 65, 72, 78, 82, 88, 45, 30 };

            RouteLabels = new List<string> { "Route A (Main Campus)", "Route B (City)", "Route C (Suburb)", "Route D (Express)" };
            RouteDistributionData = new List<int> { 35, 28, 22, 15 };

            BusLabels = new List<string> { "BUS-101", "BUS-102", "BUS-103", "BUS-104", "BUS-105" };
            BusOccupancyData = new List<int> { 85, 72, 68, 55, 42 };

            WeekLabels = new List<string> { "Week 1", "Week 2", "Week 3", "Week 4" };
            WeekRidershipData = new List<int> { 12500, 13200, 14800, 15420 };
            WeekOnTimeData = new List<int> { 92, 94, 95, 96 };
        }
    }
}