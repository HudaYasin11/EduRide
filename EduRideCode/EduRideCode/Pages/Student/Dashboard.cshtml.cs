using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class DashboardModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public DashboardModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Properties from session
        public string StudentName { get; set; } = "";
        public int StudentId { get; set; }
        public string StudentInitials { get; set; } = "ST";

        // Dashboard statistics
        public List<Bus> Buses { get; set; }
        public List<EduRideCode.Models.Route> Routes { get; set; }
        public int TotalRiders { get; set; }
        public double OnTimeRate { get; set; }
        public int ActiveBuses { get; set; }
        public int ActiveRoutes { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Console.WriteLine("=== STUDENT DASHBOARD HIT ===");

            StudentId = HttpContext.Session.GetInt32("StudentId") ?? 0;
            StudentName = HttpContext.Session.GetString("StudentName") ?? "";

            Console.WriteLine($"Session StudentId: {StudentId}");
            Console.WriteLine($"Session StudentName: {StudentName}");

            // Get StudentId from session
            StudentId = HttpContext.Session.GetInt32("StudentId") ?? 0;
            StudentName = HttpContext.Session.GetString("StudentName") ?? "";

            if (StudentId == 0)
            {
                // Try to find via UserId if session doesn't have StudentId
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId.HasValue)
                {
                    var student = await _context.Students
                        .FirstOrDefaultAsync(s => s.UserId == userId.Value);
                    if (student != null)
                    {
                        StudentId = student.StudentId;
                        StudentName = student.Name;
                        HttpContext.Session.SetInt32("StudentId", StudentId);
                        HttpContext.Session.SetString("StudentName", StudentName);
                    }
                }
            }

            if (StudentId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            // Set student initials for UI
            if (!string.IsNullOrEmpty(StudentName) && StudentName.Length >= 2)
            {
                StudentInitials = StudentName.Substring(0, 2).ToUpper();
            }

            await LoadDashboardData();

            return Page();
        }

        private async Task LoadDashboardData()
        {
            // Load active buses and routes
            Buses = await _context.Buses.Where(b => b.Status == "Active").ToListAsync();
            Routes = await _context.Routes.Where(r => r.Status == "Active").ToListAsync();

            ActiveBuses = Buses.Count;
            ActiveRoutes = Routes.Count;

            // Calculate total riders for today
            TotalRiders = await _context.Trips
                .Where(t => t.StartTime.Date == DateTime.Today)
                .SumAsync(t => t.CurrentOccupancy);

            // Calculate on-time rate from trips
            var totalTrips = await _context.Trips.CountAsync();
            var onTimeTrips = await _context.Trips
                .Where(t => t.Status == "Completed" && t.ETAMinutes <= 5)
                .CountAsync();

            OnTimeRate = totalTrips > 0 ? Math.Round((double)onTimeTrips / totalTrips * 100, 1) : 98.5;
        }
    }
}