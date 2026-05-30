using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class DashboardModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public DashboardModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Properties from session
        public string DriverName { get; set; } = "";
        public int DriverId { get; set; }

        // Properties from database
        public string AssignedBusNumber { get; set; } = "Not Assigned";
        public string CurrentRoute { get; set; } = "Not Assigned";
        public int CurrentOccupancy { get; set; }
        public int MaxCapacity { get; set; }
        public int OccupancyPercentage { get; set; }
        public int TotalStops { get; set; }
        public int CompletedStops { get; set; }
        public int OnTimeRate { get; set; }

        // Schedule for today
        public List<ScheduleItem> TodaySchedules { get; set; } = new List<ScheduleItem>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Get DriverId from session
            DriverId = HttpContext.Session.GetInt32("DriverId") ?? 0;
            DriverName = HttpContext.Session.GetString("DriverName") ?? "";

            // DEBUG: Check what we got
            Console.WriteLine($"Dashboard - DriverId from session: {DriverId}");
            Console.WriteLine($"Dashboard - DriverName from session: {DriverName}");

            if (DriverId == 0)
            {
                // Try to get from UserId if DriverId not found
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId.HasValue)
                {
                    var driver = await _context.Drivers
                        .FirstOrDefaultAsync(d => d.UserId == userId.Value);
                    if (driver != null)
                    {
                        DriverId = driver.DriverId;
                        DriverName = driver.Name;
                        Console.WriteLine($"Found driver via UserId: {DriverId}");
                    }
                }
            }

            if (DriverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadDriverData();
            await LoadScheduleData();

            return Page();
        }

        private async Task LoadDriverData()
        {
            // Get driver from database
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == DriverId);

            if (driver != null)
            {
                DriverName = driver.Name ?? DriverName;

                // Get assigned bus
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                if (bus != null)
                {
                    AssignedBusNumber = bus.BusNumber ?? "N/A";
                    CurrentOccupancy = bus.CurrentOccupancy;
                    MaxCapacity = bus.Capacity;

                    if (MaxCapacity > 0)
                    {
                        OccupancyPercentage = (CurrentOccupancy * 100) / MaxCapacity;
                    }

                    // Get route for this bus
                    var route = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                    if (route != null)
                    {
                        CurrentRoute = route.RouteName ?? "N/A";

                        // Get total stops for this route
                        TotalStops = await _context.RouteStops
                            .CountAsync(rs => rs.RouteId == route.RouteId);
                    }
                }
            }

            // Calculate on-time rate from attendance (last 30 days)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var attendances = await _context.Attendances
                .Where(a => a.DriverId == DriverId && a.Date >= thirtyDaysAgo)
                .ToListAsync();

            int totalDays = attendances.Count;
            int onTimeDays = attendances.Count(a => a.Status == "Present" && a.CheckInTime != null && a.CheckInTime.Value.Hour <= 8);

            if (totalDays > 0)
            {
                OnTimeRate = (onTimeDays * 100) / totalDays;
            }
        }

        private async Task LoadScheduleData()
        {
            // Get driver's bus and route
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == DriverId);

            if (driver != null)
            {
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                if (bus != null)
                {
                    var route = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                    if (route != null)
                    {
                        // Get stops for this route in order
                        var routeStops = await _context.RouteStops
                            .Include(rs => rs.Stop)
                            .Where(rs => rs.RouteId == route.RouteId)
                            .OrderBy(rs => rs.StopOrder)
                            .ToListAsync();

                        int sequence = 1;
                        int completedCount = 0;

                        foreach (var rs in routeStops)
                        {
                            // For demo, consider first 3 stops as completed
                            bool isCompleted = sequence <= 3;
                            bool isCurrent = sequence == 4;

                            if (isCompleted)
                            {
                                completedCount++;
                            }

                            // Calculate estimated time (7:00 AM + (sequence-1)*15 minutes)
                            var estimatedTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 7, 0, 0)
                                .AddMinutes((sequence - 1) * 15);

                            TodaySchedules.Add(new ScheduleItem
                            {
                                StopNumber = sequence,
                                StopName = rs.Stop?.StopName ?? "Unknown Stop",
                                ScheduledTime = estimatedTime.ToString("hh:mm tt"),
                                IsCompleted = isCompleted,
                                IsCurrent = isCurrent
                            });

                            sequence++;
                        }

                        CompletedStops = completedCount;
                    }
                }
            }
        }
    }

    public class ScheduleItem
    {
        public int StopNumber { get; set; }
        public string StopName { get; set; } = "";
        public string ScheduledTime { get; set; } = "";
        public bool IsCompleted { get; set; }
        public bool IsCurrent { get; set; }
    }
}