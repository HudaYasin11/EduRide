namespace EduRideCode.Models
{
    public class BusStop
    {
        public int StopId { get; set; }
        public string StopName { get; set; }
        public string Location { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public List<RouteStop> Routes { get; set; }

        public BusStop()
        {
            Routes = new List<RouteStop>();
        }

        public BusStop(string stopName, string location)
        {
            StopName = stopName;
            Location = location;
            Routes = new List<RouteStop>();
        }
    }
}
