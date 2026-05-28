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

        public List<Bus> Buses { get; set; }
        public List<EduRideCode.Models.Route> Routes { get; set; }
        public int TotalRiders { get; set; }
        public double OnTimeRate { get; set; }
        public string StudentName { get; set; }
        public string StudentInitials { get; set; }

        public DashboardModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            // Get student info from session (temp hardcoded, replace with session later)
            int studentId = 1; // Replace with HttpContext.Session.GetInt32("StudentId") ?? 1
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student != null)
            {
                StudentName = student.Name;
                StudentInitials = student.Name.Length >= 2 ? student.Name.Substring(0, 2).ToUpper() : "ST";
            }
            else
            {
                StudentName = "Student";
                StudentInitials = "ST";
            }

            // Load real data from database
            Buses = await _context.Buses.Where(b => b.Status == "Active").ToListAsync();
            Routes = await _context.Routes.Where(r => r.Status == "Active").ToListAsync();

            // Calculate statistics
            TotalRiders = await _context.Trips
                .Where(t => t.StartTime.Date == DateTime.Today)
                .SumAsync(t => t.CurrentOccupancy);

            // Calculate on-time rate
            var totalTrips = await _context.Trips.CountAsync();
            var onTimeTrips = await _context.Trips
                .Where(t => t.Status == "Completed" && t.ETAMinutes <= 5)
                .CountAsync();
            OnTimeRate = totalTrips > 0 ? (double)onTimeTrips / totalTrips * 100 : 98.5;
        }
    }
}