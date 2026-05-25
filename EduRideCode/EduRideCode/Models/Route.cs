namespace EduRideCode.Models
{
    public class Route
    {
        public int RouteId { get; set; }

        public string RouteNumber { get; set; }

        public string RouteName { get; set; }

        public string Shift { get; set; }

        public int TotalTime { get; set; }

        public int NumberOfStops { get; set; }

        public string Status { get; set; }

        public DateTime? MergedDate { get; set; }

        // Navigation
        public List<Bus> Buses { get; set; }

        public List<RouteStop> Stops { get; set; }

        public List<BusSchedule> Schedules { get; set; }

        public List<Student> Students { get; set; }

        public Route()
        {
            Status = "Active";

            Buses = new List<Bus>();

            Stops = new List<RouteStop>();

            Schedules = new List<BusSchedule>();

            Students = new List<Student>();
        }
    }
}