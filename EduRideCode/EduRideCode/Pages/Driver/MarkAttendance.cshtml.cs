using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class MarkAttendanceModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private int _driverId;  // Will get from session

        public MarkAttendanceModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Display properties
        public string DriverName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string Shift { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string CheckInTimeDisplay { get; set; } = "";
        public string CheckOutTimeDisplay { get; set; } = "";
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        // Status properties
        public bool HasCheckedIn { get; set; }
        public bool HasCheckedOut { get; set; }

        // Lists
        public List<Attendance> AttendanceHistory { get; set; } = new List<Attendance>();

        // Monthly stats
        public int PresentDays { get; set; }
        public int LateDays { get; set; }
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Get DriverId from session
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadAllData();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Get DriverId from session
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string action = Request.Form["Action"].ToString();

                if (action == "checkin")
                {
                    // Check if already checked in today
                    var existing = await _context.Attendances
                        .FirstOrDefaultAsync(a => a.DriverId == _driverId && a.Date.Date == DateTime.Today);

                    if (existing != null)
                    {
                        ErrorMessage = "You have already checked in today!";
                        await LoadAllData();
                        return Page();
                    }

                    // Create new attendance record
                    var newAttendance = new Attendance
                    {
                        DriverId = _driverId,
                        Date = DateTime.Today,
                        CheckInTime = DateTime.Now,
                        Status = "Present",
                        Remarks = "Checked in"
                    };

                    _context.Attendances.Add(newAttendance);
                    await _context.SaveChangesAsync();
                    SuccessMessage = "Check-in successful at " + DateTime.Now.ToString("hh:mm tt");
                }
                else if (action == "checkout")
                {
                    // Find today's attendance
                    var attendance = await _context.Attendances
                        .FirstOrDefaultAsync(a => a.DriverId == _driverId && a.Date.Date == DateTime.Today);

                    if (attendance == null)
                    {
                        ErrorMessage = "You must check in first before checking out!";
                        await LoadAllData();
                        return Page();
                    }

                    if (attendance.CheckOutTime != null)
                    {
                        ErrorMessage = "You have already checked out today!";
                        await LoadAllData();
                        return Page();
                    }

                    // Update checkout time
                    attendance.CheckOutTime = DateTime.Now;
                    attendance.Remarks = "Checked out";
                    await _context.SaveChangesAsync();
                    SuccessMessage = "Check-out successful at " + DateTime.Now.ToString("hh:mm tt");
                }

                await LoadAllData();
                return Page();
            }
            catch (DbUpdateException ex)
            {
                ErrorMessage = "Database error: " + (ex.InnerException?.Message ?? ex.Message);
                await LoadAllData();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                await LoadAllData();
                return Page();
            }
        }

        private async Task LoadAllData()
        {
            await LoadDriverInfo();
            await LoadTodayAttendance();
            await LoadAttendanceHistory();
            await LoadMonthlyStats();
        }

        private async Task LoadDriverInfo()
        {
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == _driverId);

            if (driver != null)
            {
                DriverName = driver.Name ?? "Unknown";

                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                if (bus != null)
                {
                    BusNumber = bus.BusNumber ?? "N/A";

                    var route = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                    if (route != null)
                    {
                        RouteName = route.RouteName ?? "N/A";
                        Shift = route.Shift ?? "N/A";
                    }
                    else
                    {
                        RouteName = "No Route";
                        Shift = "N/A";
                    }
                }
                else
                {
                    BusNumber = "No Bus";
                    RouteName = "No Route";
                    Shift = "N/A";
                }
            }
            else
            {
                DriverName = "Driver Not Found";
                BusNumber = "N/A";
                RouteName = "N/A";
                Shift = "N/A";
            }
        }

        private async Task LoadTodayAttendance()
        {
            var todayAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.DriverId == _driverId && a.Date.Date == DateTime.Today);

            if (todayAttendance != null)
            {
                if (todayAttendance.CheckInTime != null)
                {
                    HasCheckedIn = true;
                    CheckInTimeDisplay = todayAttendance.CheckInTime.Value.ToString("hh:mm tt");
                }
                else
                {
                    HasCheckedIn = false;
                    CheckInTimeDisplay = "";
                }

                if (todayAttendance.CheckOutTime != null)
                {
                    HasCheckedOut = true;
                    CheckOutTimeDisplay = todayAttendance.CheckOutTime.Value.ToString("hh:mm tt");
                }
                else
                {
                    HasCheckedOut = false;
                    CheckOutTimeDisplay = "";
                }
            }
            else
            {
                HasCheckedIn = false;
                HasCheckedOut = false;
                CheckInTimeDisplay = "";
                CheckOutTimeDisplay = "";
            }
        }

        private async Task LoadAttendanceHistory()
        {
            AttendanceHistory = await _context.Attendances
                .Where(a => a.DriverId == _driverId)
                .OrderByDescending(a => a.Date)
                .Take(10)
                .ToListAsync();
        }

        private async Task LoadMonthlyStats()
        {
            DateTime startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            var monthAttendances = await _context.Attendances
                .Where(a => a.DriverId == _driverId && a.Date >= startDate && a.Date <= endDate)
                .ToListAsync();

            int presentCount = 0;
            int lateCount = 0;

            foreach (var att in monthAttendances)
            {
                if (att.Status == "Present" && att.CheckInTime != null)
                {
                    presentCount++;
                }
                if (att.Status == "Late")
                {
                    lateCount++;
                }
            }

            PresentDays = presentCount;
            LateDays = lateCount;

            int totalDaysInMonth = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            AbsentDays = totalDaysInMonth - monthAttendances.Count;
            if (AbsentDays < 0) AbsentDays = 0;
            TotalWorkingDays = totalDaysInMonth;
        }
    }
}