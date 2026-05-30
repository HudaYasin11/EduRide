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

        public string DriverName { get; set; } = "";
        public int DriverId { get; set; }

        public string AssignedBusNumber { get; set; } = "Not Assigned";
        public string CurrentRoute { get; set; } = "Not Assigned";
        public int CurrentOccupancy { get; set; }
        public int MaxCapacity { get; set; }
        public int OccupancyPercentage { get; set; }
        public int TotalStops { get; set; }
        public int CompletedStops { get; set; }
        public int OnTimeRate { get; set; }

        public List<ScheduleItem> TodaySchedules { get; set; } = new List<ScheduleItem>();

        public async Task<IActionResult> OnGetAsync()
        {
            DriverId = HttpContext.Session.GetInt32("DriverId") ?? 0;
            DriverName = HttpContext.Session.GetString("DriverName") ?? "";

            Console.WriteLine($"Dashboard - DriverId from session: {DriverId}");
            Console.WriteLine($"Dashboard - DriverName from session: {DriverName}");

            if (DriverId == 0)
            {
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
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == DriverId);

            if (driver != null)
            {
                DriverName = driver.Name ?? DriverName;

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

                    var route = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                    if (route != null)
                    {
                        CurrentRoute = route.RouteName ?? "N/A";

                        TotalStops = await _context.RouteStops
                            .CountAsync(rs => rs.RouteId == route.RouteId);
                    }
                }
            }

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
                        var routeStops = await _context.RouteStops
                            .Include(rs => rs.Stop)
                            .Where(rs => rs.RouteId == route.RouteId)
                            .OrderBy(rs => rs.StopOrder)
                            .ToListAsync();

                        int sequence = 1;
                        int completedCount = 0;

                        foreach (var rs in routeStops)
                        {
                            bool isCompleted = sequence <= 3;
                            bool isCurrent = sequence == 4;

                            if (isCompleted)
                            {
                                completedCount++;
                            }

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