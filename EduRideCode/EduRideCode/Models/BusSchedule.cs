namespace EduRideCode.Models
{
    public class BusSchedule
    {
        public int ScheduleId { get; set; }
        public int RouteId { get; set; }
        public string DayOfWeek { get; set; }  // Monday, Tuesday, etc.
        public string StopName { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public string Shift { get; set; } 
        public Route Route { get; set; }

        public BusSchedule()
        {
        }

        public BusSchedule(int routeId, string dayOfWeek, string stopName, TimeSpan arrival, TimeSpan departure, string shift)
        {
            RouteId = routeId;
            DayOfWeek = dayOfWeek;
            StopName = stopName;
            ArrivalTime = arrival;
            DepartureTime = departure;
            Shift = shift;
        }
    }

}
