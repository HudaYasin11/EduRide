using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EduRideCode.Models;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class MarkAttendanceModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private int DriverId = 1;  // TODO: Replace with session

        public MarkAttendanceModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Page display properties
        public string DriverName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string Shift { get; set; } = "";
        public string RouteName { get; set; } = "";

        // Today's attendance status
        public Attendance TodayAttendance { get; set; } = new Attendance();  // ✅ FIXED
        public bool HasCheckedIn { get; set; }
        public bool HasCheckedOut { get; set; }
        public string CheckInTimeDisplay { get; set; } = "";
        public string CheckOutTimeDisplay { get; set; } = "";

        // History
        public List<Attendance> AttendanceHistory { get; set; } = new();

        // Monthly stats
        public int PresentDays { get; set; }
        public int LateDays { get; set; }
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }

        // Form input
        [BindProperty]
        public string Action { get; set; } = "";

        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }
}