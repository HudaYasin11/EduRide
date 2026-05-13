using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Driver
{
    public class MarkAttendanceModel : PageModel
    {
        [BindProperty]
        public string ShiftType { get; set; } = "Morning";

        [BindProperty]
        public string AttendanceType { get; set; } = "CheckIn";

        [BindProperty]
        public decimal CurrentMileage { get; set; }

        [BindProperty]
        public string Notes { get; set; } = "";

        [BindProperty]
        public string Status { get; set; } = "Present";

        // Driver Info
        public string DriverName { get; set; } = "Mr Boota";
        public string DriverId { get; set; } = "DRV-123";
        public string AssignedBusNumber { get; set; } = "BUS-13";

        // Attendance Status
        public bool HasCheckedIn { get; set; }
        public bool HasCheckedOut { get; set; }
        public string CheckInTime { get; set; } = "";

        // History & Stats
        public List<AttendanceRecord> AttendanceHistory { get; set; } = new();
        public int PresentDays { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
        public int AbsentDays { get; set; }
        public int TotalWorkingDays { get; set; }

        public void OnGet()
        {
            LoadDriverData();
            LoadAttendanceHistory();
            LoadMonthlyStats();
        }

        public IActionResult OnPost()
        {
            LoadDriverData();

            if (AttendanceType == "CheckIn")
            {
                if (!HasCheckedIn)
                {
                    // Process check-in
                    TempData["Success"] = $"✅ Check-in successful at {DateTime.Now:hh:mm tt}. Bus mileage: {CurrentMileage} km";
                    HasCheckedIn = true;
                    CheckInTime = DateTime.Now.ToString("hh:mm tt");
                }
                else
                {
                    ModelState.AddModelError("", "You have already checked in today!");
                }
            }
            else // CheckOut
            {
                if (HasCheckedIn && !HasCheckedOut)
                {
                    // Process check-out
                    TempData["Success"] = $"🔚 Check-out successful at {DateTime.Now:hh:mm tt}. Total duty hours calculated.";
                    HasCheckedOut = true;
                }
                else if (!HasCheckedIn)
                {
                    ModelState.AddModelError("", "You must check in first before checking out!");
                }
                else if (HasCheckedOut)
                {
                    ModelState.AddModelError("", "You have already checked out today!");
                }
            }

            LoadAttendanceHistory();
            LoadMonthlyStats();
            return Page();
        }

        private void LoadDriverData()
        {
            // In real app, this would come from database based on logged-in driver
            DriverName = "John Smith";
            DriverId = "DRV-1001";
            AssignedBusNumber = "BUS-101";

            // Check if already checked in today (would check database)
            // For demo, we'll simulate based on some logic
            HasCheckedIn = false; // This would come from DB
            HasCheckedOut = false; // This would come from DB
        }

        private void LoadAttendanceHistory()
        {
            // Dummy attendance history
            AttendanceHistory = new List<AttendanceRecord>
            {
                new() { Date = "2026-05-12", ShiftType = "Morning", CheckInTime = "06:15 AM", CheckOutTime = "02:30 PM", Status = "Present" },
                new() { Date = "2026-05-11", ShiftType = "Morning", CheckInTime = "06:00 AM", CheckOutTime = "02:00 PM", Status = "Present" },
                new() { Date = "2026-05-10", ShiftType = "Evening", CheckInTime = "02:15 PM", CheckOutTime = "10:00 PM", Status = "Late" },
                new() { Date = "2026-05-09", ShiftType = "Morning", CheckInTime = "", CheckOutTime = "", Status = "OnLeave" },
                new() { Date = "2026-05-08", ShiftType = "Morning", CheckInTime = "06:00 AM", CheckOutTime = "02:00 PM", Status = "Present" }
            };
        }

        private void LoadMonthlyStats()
        {
            // Dummy monthly statistics
            PresentDays = 18;
            LateDays = 2;
            LeaveDays = 1;
            AbsentDays = 0;
            TotalWorkingDays = 21;
        }
    }

    public class AttendanceRecord
    {
        public string Date { get; set; } = "";
        public string ShiftType { get; set; } = "";
        public string CheckInTime { get; set; } = "";
        public string CheckOutTime { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
