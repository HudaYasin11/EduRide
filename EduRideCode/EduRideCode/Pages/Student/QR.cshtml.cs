using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideGUI.Pages.Student
{
    public class ScanQRModel : PageModel
    {
        public string UserInitials { get; set; } = "ST";
        public BusInfo BusInfo { get; set; }
        public string ManualCode { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
        }
    }

    public class BusInfo
    {
        public string BusNumber { get; set; }
        public string RouteName { get; set; }
        public string DriverName { get; set; }
        public string CurrentStop { get; set; }
        public string NextStop { get; set; }
        public int ETA { get; set; }
        public int Occupancy { get; set; }
    }
}