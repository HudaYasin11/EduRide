using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Driver
{
    public class AssignedRouteModel : PageModel
    {
        public string RouteName { get; set; } = "University Line - North";
        public string RouteCode { get; set; } = "RTE-101";
        public string BusNumber { get; set; } = "BUS-101";
        public double TotalDistance { get; set; } = 24.5;
        public int EstimatedDuration { get; set; } = 45;
        public List<RouteStop> RouteStops { get; set; } = new();
        public void OnGet()
        {
            RouteStops = new List<RouteStop>
            {
                new() { Sequence = 1, StopName = "Main Campus Stop", Address = "University Main Gate", ArrivalTime = "07:00 AM", StudentsBoarding = 25, IsCompleted = true, IsCurrent = false },
                new() { Sequence = 2, StopName = "City Center", Address = "Main Boulevard", ArrivalTime = "07:30 AM", StudentsBoarding = 18, IsCompleted = true, IsCurrent = false },
                new() { Sequence = 3, StopName = "Iqbal Town", Address = "Karim Market", ArrivalTime = "08:00 AM", StudentsBoarding = 12, IsCompleted = false, IsCurrent = true },
                new() { Sequence = 4, StopName = "East Colony", Address = "Near Park", ArrivalTime = "08:30 AM", StudentsBoarding = 8, IsCompleted = false, IsCurrent = false },
                new() { Sequence = 5, StopName = "University Gate", Address = "Back Gate Entry", ArrivalTime = "09:00 AM", StudentsBoarding = 5, IsCompleted = false, IsCurrent = false }
            };
        }
    }

    public class RouteStop
    {
        public int Sequence { get; set; }
        public string StopName { get; set; } = "";
        public string Address { get; set; } = "";
        public string ArrivalTime { get; set; } = "";
        public int StudentsBoarding { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsCurrent { get; set; }
    }
}
   
