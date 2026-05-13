using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Driver
{
    public class DashboardModel : PageModel
    {
        public string DriverName { get; set; } = "mr boota";
        public string AssignedBusNumber { get; set; } = "BUS-13";
        public string CurrentRoute { get; set; } = "Route A - wahdat road";
        public int CurrentOccupancy { get; set; } = 35;
        public int MaxCapacity { get; set; } = 60;
        public List<ScheduleItem> TodaySchedules { get; set; } = new();

        public void OnGet()
        {
            TodaySchedules = new List<ScheduleItem>
            {
                new() { Time = "07:00 AM", StopName = "Main Campus Stop", IsCompleted = true, IsUpcoming = false },
                new() { Time = "07:30 AM", StopName = "City Center", IsCompleted = true, IsUpcoming = false },
                new() { Time = "08:00 AM", StopName = "North Town", IsCompleted = false, IsUpcoming = false },
                new() { Time = "08:30 AM", StopName = "University Gate", IsCompleted = false, IsUpcoming = true }
            };
        }
    }

    public class ScheduleItem
    {
        public string Time { get; set; } = "";
        public string StopName { get; set; } = "";
        public bool IsCompleted { get; set; }
        public bool IsUpcoming { get; set; }
    }
}

