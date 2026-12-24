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
    public class BusSchedulesModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string SelectedRoute { get; set; }

        [BindProperty]
        public string SelectedDay { get; set; }

        [BindProperty]
        public string SelectedShift { get; set; }

        public List<ScheduleDisplay> Schedules { get; set; }
        public List<string> Routes { get; set; }
        public List<string> Days { get; set; }
        public List<string> Shifts { get; set; }

        public BusSchedulesModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync(string? route)
        {
            if (!string.IsNullOrEmpty(route))
            {
                SelectedRoute = route;
            }

            // Load filter options
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .Select(r => r.RouteName)
                .ToListAsync();

            Days = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            Shifts = new List<string> { "Morning", "Evening" };

            await LoadSchedules();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .Select(r => r.RouteName)
                .ToListAsync();

            Days = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            Shifts = new List<string> { "Morning", "Evening" };

            await LoadSchedules();
            return Page();
        }

        private async Task LoadSchedules()
        {
            var query = _context.BusSchedules
                .Include(s => s.Route)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SelectedRoute))
            {
                query = query.Where(s => s.Route != null && s.Route.RouteName == SelectedRoute);
            }

            if (!string.IsNullOrEmpty(SelectedDay))
            {
                query = query.Where(s => s.DayOfWeek == SelectedDay);
            }

            if (!string.IsNullOrEmpty(SelectedShift))
            {
                query = query.Where(s => s.Shift == SelectedShift);
            }

            var schedules = await query.ToListAsync();

            Schedules = schedules.Select(s => new ScheduleDisplay
            {
                RouteName = s.Route?.RouteName ?? "Unknown",
                StopName = s.StopName,
                ArrivalTime = s.ArrivalTime.ToString(@"hh\:mm"),
                DepartureTime = s.DepartureTime.ToString(@"hh\:mm"),
                Shift = s.Shift,
                DayOfWeek = s.DayOfWeek
            }).ToList();
        }
    }

    public class ScheduleDisplay
    {
        public string RouteName { get; set; }
        public string StopName { get; set; }
        public string ArrivalTime { get; set; }
        public string DepartureTime { get; set; }
        public string Shift { get; set; }
        public string DayOfWeek { get; set; }
    }
}