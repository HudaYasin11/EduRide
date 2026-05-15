namespace EduRideCode.Models
{
    public class Bus
    {

        public int BusId { get; set; }
        public string BusNumber { get; set; }
        public int Capacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public string Status { get; set; }  // Active, Maintenance, Inactive
        public int DriverId { get; set; }
        public int RouteId { get; set; }
        public int TotalRouteTime { get; set; }
        public DateTime CreatedAt { get; set; }

        public Bus()
        {
            Capacity = 65;
            CurrentOccupancy = 0;
            Status = "Active";
            CreatedAt = DateTime.Now;
        }

        public Bus(string busNumber, int capacity)
        {
            BusNumber = busNumber;
            Capacity = capacity;
            CurrentOccupancy = 0;
            Status = "Active";
            CreatedAt = DateTime.Now;
        }
    }
}
