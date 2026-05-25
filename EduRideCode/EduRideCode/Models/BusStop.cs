namespace EduRideCode.Models
{
    public class BusStop
    {
        public int StopId { get; set; }

        public string StopName { get; set; }

        public string Location { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        // Navigation
        public List<RouteStop> RouteStops { get; set; }

        public BusStop()
        {
            RouteStops = new List<RouteStop>();
        }
    }
}