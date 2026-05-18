using Org.BouncyCastle.Asn1.Mozilla;
using System.Runtime.Intrinsics.X86;

namespace EduRideCode.Models
{
    public class Trip
    {
        public int TripId { get; set; }
        public int BusId { get; set; }
        public int RouteId { get; set; }
        public int DriverId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int StartOccupancy { get; set; }
        public int CurrentOccupancy { get; set; }
        public double CurrentLatitude { get; set; }
        public double CurrentLongitude { get; set; }
        public string CurrentStop { get; set; }
        public string NextStop { get; set; }
        public int ETAMinutes { get; set; }
        public string Status { get; set; } 
        public Bus Bus { get; set; }
        public Route Route { get; set; }
        public Driver Driver { get; set; }
        public int Speed { get; set; }

        public Trip()
        {
            StartTime = DateTime.Now;
            Status = "Active";
            StartOccupancy = 0;
            CurrentOccupancy = 0;
        }
        public Trip(int busId, int routeId, int driverId)
        {
            BusId = busId;
            RouteId = routeId;
            DriverId = driverId;
            StartTime = DateTime.Now;
            Status = "Active";
            StartOccupancy = 0;
            CurrentOccupancy = 0;
        }
    }
}
