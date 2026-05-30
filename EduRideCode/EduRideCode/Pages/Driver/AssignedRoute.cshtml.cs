using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EduRideCode.Models;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class AssignedRouteModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public AssignedRouteModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Driver ID - will get from session
        private int DriverId;

        public string RouteName { get; set; } = "";
        public string RouteNumber { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string Shift { get; set; } = "";
        public int EstimatedDuration { get; set; }
        public int TotalStops { get; set; }
        public List<RouteStop> RouteStops { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Get DriverId from session
            DriverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (DriverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadRouteData();
            return Page();
        }

        private async Task LoadRouteData()
        {
            // Step 1: Find the driver
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == DriverId);

            if (driver == null)
            {
                RouteName = "Driver not found";
                RouteNumber = "N/A";
                BusNumber = "N/A";
                return;
            }

            // Step 2: Find the bus assigned to this driver
            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

            if (bus == null)
            {
                RouteName = "No bus assigned";
                RouteNumber = "N/A";
                BusNumber = "N/A";
                return;
            }

            BusNumber = bus.BusNumber;

            // Step 3: Find the route for this bus
            var route = await _context.Routes
                .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

            if (route == null)
            {
                RouteName = "No route found";
                return;
            }

            RouteNumber = route.RouteNumber;
            RouteName = route.RouteName;
            Shift = route.Shift;
            EstimatedDuration = route.TotalTime;

            // Step 4: Get stops for this route in order
            var routeStops = await _context.RouteStops
                .Include(rs => rs.Stop)
                .Where(rs => rs.RouteId == route.RouteId)
                .OrderBy(rs => rs.StopOrder)
                .ToListAsync();

            TotalStops = routeStops.Count;

            int sequence = 1;
            foreach (var rs in routeStops)
            {
                var stop = new RouteStop
                {
                    Sequence = sequence,
                    StopName = rs.Stop?.StopName ?? "Unknown Stop",
                    Address = rs.Stop?.Location ?? "",
                    DistanceFromPrevious = rs.DistanceFromPrevious,
                    EstimatedTimeMinutes = rs.EstimatedTimeMinutes,
                    IsCompleted = false,
                    IsCurrent = (sequence == 3)
                };
                RouteStops.Add(stop);
                sequence++;
            }
        }
    }

    public class RouteStop
    {
        public int Sequence { get; set; }
        public string StopName { get; set; } = "";
        public string Address { get; set; } = "";
        public double DistanceFromPrevious { get; set; }
        public int EstimatedTimeMinutes { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsCurrent { get; set; }
    }
}