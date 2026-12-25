using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class ScanQRModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string ManualCode { get; set; }

        public BusInfoDisplay BusInfo { get; set; }
        public string UserInitials { get; set; }

        public ScanQRModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var student = await _context.Students.FindAsync(studentId.Value);
            UserInitials = student?.Name?.Length >= 2 ? student.Name.Substring(0, 2).ToUpper() : "ST";
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var student = await _context.Students.FindAsync(studentId.Value);
            UserInitials = student?.Name?.Length >= 2 ? student.Name.Substring(0, 2).ToUpper() : "ST";

            if (string.IsNullOrEmpty(ManualCode))
            {
                TempData["ErrorMessage"] = "Please enter a Bus ID or Stop ID";
                return Page();
            }

            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.BusNumber == ManualCode.ToUpper());

            if (bus == null)
            {
                TempData["ErrorMessage"] = $"Bus {ManualCode} not found";
                return Page();
            }

            // ✅ FIX: Use EduRideCode.Models.Route explicitly
            EduRideCode.Models.Route route = null;
            if (bus.RouteId > 0)
            {
                route = await _context.Routes
                    .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);
            }

            var currentTrip = await _context.Trips
                .FirstOrDefaultAsync(t => t.BusId == bus.BusId && t.Status == "Active");

            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.AssignedBusId == bus.BusId);

            // ✅ Now access RouteName
            string routeName = route != null ? route.RouteName : "Unknown";

            int occupancyPercent = bus.Capacity > 0
                ? System.Math.Min(100, (int)System.Math.Round((double)bus.CurrentOccupancy / bus.Capacity * 100))
                : 0;

            BusInfo = new BusInfoDisplay
            {
                BusNumber = bus.BusNumber,
                RouteName = routeName,
                DriverName = driver?.Name ?? "Not Assigned",
                CurrentStop = currentTrip?.CurrentStop ?? "Unknown",
                NextStop = currentTrip?.NextStop ?? "Unknown",
                ETA = currentTrip?.ETAMinutes ?? 5,
                Occupancy = bus.CurrentOccupancy,
                Capacity = bus.Capacity,
                OccupancyPercent = occupancyPercent
            };

            return Page();
        }
    }

    public class BusInfoDisplay
    {
        public string BusNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string DriverName { get; set; } = "";
        public string CurrentStop { get; set; } = "";
        public string NextStop { get; set; } = "";
        public int ETA { get; set; }
        public int Occupancy { get; set; }
        public int Capacity { get; set; }
        public int OccupancyPercent { get; set; }
    }
}