namespace EduRideCode.Models
{
    public class RouteStop
    {
        public int RouteStopId { get; set; }
        public int RouteId { get; set; }
        public int StopId { get; set; }
        public int StopOrder { get; set; }
        public double DistanceFromPrevious { get; set; }
        public int EstimatedTimeMinutes { get; set; }

        public BusStop Stop { get; set; }

        public RouteStop()
        {
        }

        public RouteStop(int routeId, int stopId, int stopOrder)
        {
            RouteId = routeId;
            StopId = stopId;
            StopOrder = stopOrder;
        }
    }
}
