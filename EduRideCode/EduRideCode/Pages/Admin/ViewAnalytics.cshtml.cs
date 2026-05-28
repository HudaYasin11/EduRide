using EduRideCode.BL;
using EduRideCode.BL.Logging;
using EduRideCode.Models;
using EduRideCode.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace EduRideCode.Pages.Admin
{
    public class AnalyticsModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;
        private readonly EduRideCode.Services.ReportGenerator _reportGenerator;

        public AnalyticsModel(EduRideDbContext context, IAppLogger logger, EduRideCode.Services.ReportGenerator reportGenerator)
        {
            _context = context;
            _logger = logger;
            _reportGenerator = reportGenerator;
        }

        // Summary Stats
        public int TotalBuses { get; set; }
        public int TotalRoutes { get; set; }
        public int TotalDrivers { get; set; }
        public int TotalStudents { get; set; }
        public int PendingComplaints { get; set; }
        public int UnpaidChallans { get; set; }
        public decimal TotalUnpaidAmount { get; set; }
        public double AverageOccupancy { get; set; }
        public int OnTimeRate { get; set; }
        public string PeakHour { get; set; } = "8:00 AM - 9:00 AM";
        public string MostActiveRoute { get; set; } = "";
        public int ComplaintResolutionRate { get; set; }

        // Chart Data (as JSON strings)
        public string OccupancyData { get; set; } = "[]";
        public string OccupancyLabels { get; set; } = "[]";
        public string RouteDistributionLabels { get; set; } = "[]";
        public string RouteDistributionData { get; set; } = "[]";
        public string BusOccupancyLabels { get; set; } = "[]";
        public string BusOccupancyData { get; set; } = "[]";
        public string WeeklyRidershipData { get; set; } = "[]";
        public string WeeklyOnTimeData { get; set; } = "[]";
        public string WeekLabels { get; set; } = "[]";

        // Date Range
        public string StartDate { get; set; } = "";
        public string EndDate { get; set; } = "";

        public async Task OnGetAsync(string startDate, string endDate)
        {
            // Set date range (default last 30 days)
            StartDate = string.IsNullOrEmpty(startDate) ? DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd") : startDate;
            EndDate = string.IsNullOrEmpty(endDate) ? DateTime.Now.ToString("yyyy-MM-dd") : endDate;

            await LoadSummaryStats();
            await LoadChartData();
        }

        private async Task LoadSummaryStats()
        {
            TotalBuses = await _context.Buses.CountAsync();
            TotalRoutes = await _context.Routes.CountAsync(r => r.Status == "Active");
            TotalDrivers = await _context.Drivers.CountAsync();
            TotalStudents = await _context.Students.CountAsync();
            PendingComplaints = await _context.Complaints.CountAsync(c => c.Status == "Pending");

            var unpaidChallans = await _context.Challans.Where(c => c.Status == "Unpaid").ToListAsync();
            UnpaidChallans = unpaidChallans.Count;
            TotalUnpaidAmount = unpaidChallans.Sum(c => c.Amount);

            // Average Occupancy
            var buses = await _context.Buses.ToListAsync();
            if (buses.Any())
            {
                AverageOccupancy = Math.Round(buses.Average(b => (double)b.CurrentOccupancy / b.Capacity * 100), 1);
            }

            // On-Time Rate
            var trips = await _context.Trips.ToListAsync();
            if (trips.Any())
            {
                var onTimeTrips = trips.Count(t => t.Status == "OnTime");
                OnTimeRate = (int)Math.Round((double)onTimeTrips / trips.Count * 100);
            }
            else
            {
                OnTimeRate = 94;
            }

            // Most Active Route
            var studentsByRoute = await _context.Students
                .GroupBy(s => s.RouteId)
                .Select(g => new { RouteId = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .FirstOrDefaultAsync();

            if (studentsByRoute != null)
            {
                var route = await _context.Routes.FindAsync(studentsByRoute.RouteId);
                MostActiveRoute = route?.RouteNumber ?? "Route A";
            }
            else
            {
                MostActiveRoute = "Route A";
            }

            // Complaint Resolution Rate
            var totalComplaints = await _context.Complaints.CountAsync();
            var resolvedComplaints = await _context.Complaints.CountAsync(c => c.Status == "Resolved");
            if (totalComplaints > 0)
            {
                ComplaintResolutionRate = (int)Math.Round((double)resolvedComplaints / totalComplaints * 100);
            }
            else
            {
                ComplaintResolutionRate = 0;
            }
        }

        private async Task LoadChartData()
        {
            // 1. Weekly Occupancy Trends (last 7 days)
            var occupancyLabelsList = new List<string>();
            var occupancyValues = new List<int>();

            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Now.AddDays(-i);
                occupancyLabelsList.Add(day.ToString("ddd"));

                var tripsOnDay = await _context.Trips
                    .Where(t => t.StartTime.Date == day.Date)
                    .ToListAsync();

                if (tripsOnDay.Any())
                {
                    double avgOccupancy = tripsOnDay.Average(t => (double)t.CurrentOccupancy / 65 * 100);
                    occupancyValues.Add((int)avgOccupancy);
                }
                else
                {
                    occupancyValues.Add(0);
                }
            }

            OccupancyLabels = JsonSerializer.Serialize(occupancyLabelsList);
            OccupancyData = JsonSerializer.Serialize(occupancyValues);

            // 2. Route Distribution (top 5 routes by student count)
            var routeDistribution = await _context.Students
                .GroupBy(s => s.RouteId)
                .Select(g => new { RouteId = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();

            var routeLabelsList = new List<string>();
            var routeDataList = new List<int>();

            foreach (var item in routeDistribution)
            {
                var route = await _context.Routes.FindAsync(item.RouteId);
                routeLabelsList.Add(route?.RouteNumber ?? $"Route {item.RouteId}");
                routeDataList.Add(item.Count);
            }

            if (!routeLabelsList.Any())
            {
                routeLabelsList = new List<string> { "No Data" };
                routeDataList = new List<int> { 1 };
            }

            RouteDistributionLabels = JsonSerializer.Serialize(routeLabelsList);
            RouteDistributionData = JsonSerializer.Serialize(routeDataList);

            // 3. Bus Occupancy (top 6 buses)
            var buses = await _context.Buses.Take(6).ToListAsync();
            var busLabelsList = new List<string>();
            var busDataList = new List<int>();

            foreach (var bus in buses)
            {
                busLabelsList.Add(bus.BusNumber);
                int occupancyPercent = bus.Capacity > 0 ? (int)((double)bus.CurrentOccupancy / bus.Capacity * 100) : 0;
                busDataList.Add(occupancyPercent);
            }

            BusOccupancyLabels = JsonSerializer.Serialize(busLabelsList);
            BusOccupancyData = JsonSerializer.Serialize(busDataList);

            // 4. Weekly Trends (last 4 weeks)
            var weekLabelsList = new List<string>();
            var ridershipDataList = new List<int>();
            var onTimeDataList = new List<int>();

            for (int i = 3; i >= 0; i--)
            {
                var weekStart = DateTime.Now.AddDays(-(i * 7 + 7));
                var weekEnd = weekStart.AddDays(6);
                weekLabelsList.Add($"Week {4 - i}");

                var tripsInWeek = await _context.Trips
                    .Where(t => t.StartTime.Date >= weekStart.Date && t.StartTime.Date <= weekEnd.Date)
                    .ToListAsync();

                ridershipDataList.Add(tripsInWeek.Sum(t => t.StartOccupancy + t.CurrentOccupancy));

                if (tripsInWeek.Any())
                {
                    int onTimeCount = tripsInWeek.Count(t => t.Status == "OnTime");
                    onTimeDataList.Add((int)((double)onTimeCount / tripsInWeek.Count * 100));
                }
                else
                {
                    onTimeDataList.Add(92);
                }
            }

            WeekLabels = JsonSerializer.Serialize(weekLabelsList);
            WeeklyRidershipData = JsonSerializer.Serialize(ridershipDataList);
            WeeklyOnTimeData = JsonSerializer.Serialize(onTimeDataList);
        }

        // POST handler for Attendance Report
        public async Task<IActionResult> OnPostExportAttendanceAsync(string startDate, string endDate)
        {
            try
            {
                DateTime fromDate = string.IsNullOrEmpty(startDate) ? DateTime.Now.AddDays(-30) : DateTime.Parse(startDate);
                DateTime toDate = string.IsNullOrEmpty(endDate) ? DateTime.Now : DateTime.Parse(endDate);

                var attendances = await _context.Attendances
                    .Include(a => a.Driver)
                    .Where(a => a.Date >= fromDate && a.Date <= toDate)
                    .ToListAsync();

                if (!attendances.Any())
                {
                    TempData["Error"] = "No attendance data found for the selected date range.";
                    return RedirectToPage();
                }

                byte[] pdfBytes = _reportGenerator.GenerateAttendanceReportPDF(attendances, fromDate, toDate);

                _logger.Information($"Attendance report exported for {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");
                return File(pdfBytes, "application/pdf", $"Attendance_Report_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating attendance report");
                TempData["Error"] = $"Error generating report: {ex.Message}";
                return RedirectToPage();
            }
        }

        // POST handler for Challan Report
        public async Task<IActionResult> OnPostExportChallanAsync(string startDate, string endDate)
        {
            try
            {
                DateTime fromDate = string.IsNullOrEmpty(startDate) ? DateTime.Now.AddDays(-30) : DateTime.Parse(startDate);
                DateTime toDate = string.IsNullOrEmpty(endDate) ? DateTime.Now : DateTime.Parse(endDate);

                var challans = await _context.Challans
                    .Include(c => c.Bus)
                    .Where(c => c.IssueDate >= fromDate && c.IssueDate <= toDate)
                    .ToListAsync();

                if (!challans.Any())
                {
                    TempData["Error"] = "No challan data found for the selected date range.";
                    return RedirectToPage();
                }

                byte[] pdfBytes = _reportGenerator.GenerateAllChallansReportPDF(challans, fromDate, toDate);

                _logger.Information($"Challan report exported for {fromDate:yyyy-MM-dd} to {toDate:yyyy-MM-dd}");
                return File(pdfBytes, "application/pdf", $"Challan_Report_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating challan report");
                TempData["Error"] = $"Error generating report: {ex.Message}";
                return RedirectToPage();
            }
        }

        // POST handler for Occupancy Report
        public async Task<IActionResult> OnPostExportOccupancyAsync(string startDate, string endDate)
        {
            try
            {
                var buses = await _context.Buses.ToListAsync();

                if (!buses.Any())
                {
                    TempData["Error"] = "No bus data found.";
                    return RedirectToPage();
                }

                byte[] pdfBytes = _reportGenerator.GenerateBusOccupancyReportPDF(buses);

                _logger.Information($"Occupancy report exported");
                return File(pdfBytes, "application/pdf", $"Occupancy_Report_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error generating occupancy report");
                TempData["Error"] = $"Error generating report: {ex.Message}";
                return RedirectToPage();
            }
        }
    }
}