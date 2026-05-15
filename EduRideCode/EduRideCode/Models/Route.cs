namespace EduRideCode.Models
{
    public class Route
    {
        public int RouteId { get; set; }
        public string RouteNumber { get; set; }
        public string RouteName { get; set; }
        public int BusId { get; set; }
        public string Shift { get; set; }  // Morning, Evening
        public int TotalTime { get; set; }
        public int NumberOfStops { get; set; }
        public string Status { get; set; }  // Active, Merged
        public DateTime? MergedDate { get; set; }

        public List<RouteStop> Stops { get; set; }
        public List<BusSchedule> Schedules { get; set; }

        public Route()
        {
            Status = "Active";
            Stops = new List<RouteStop>();
            Schedules = new List<BusSchedule>();
        }

        public Route(string routeNumber, string routeName, string shift)
        {
            RouteNumber = routeNumber;
            RouteName = routeName;
            Shift = shift;
            Status = "Active";
            Stops = new List<RouteStop>();
            Schedules = new List<BusSchedule>();
        }
    }
}
