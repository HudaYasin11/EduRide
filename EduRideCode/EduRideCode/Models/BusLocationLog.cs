namespace EduRideCode.Models
{
    public class BusLocationLog
    {

        public int LogId { get; set; }
        public int BusId { get; set; }
        public int TripId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        public int Speed { get; set; } 

        public Bus Bus { get; set; }
        public Trip Trip { get; set; }

        public BusLocationLog()
        {
            Timestamp = DateTime.Now;
        }

        public BusLocationLog(int busId, int tripId, double lat, double lng)
        {
            BusId = busId;
            TripId = tripId;
            Latitude = lat;
            Longitude = lng;
            Timestamp = DateTime.Now;
        }

    }
}
