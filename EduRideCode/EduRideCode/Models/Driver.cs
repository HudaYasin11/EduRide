using EduRideCode.Models;

namespace EduRideCode.Models  // ← ADD THIS LINE
{
    public class Driver
    {
        public int DriverId { get; set; }

        // FK
        public int UserId { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public int Age { get; set; }

        public string LicenseNumber { get; set; }

        public decimal Salary { get; set; }

        public DateTime CreatedAt { get; set; }

        // ADD THIS - FK to Bus
        public int AssignedBusId { get; set; }

        // Navigation
        public User User { get; set; }

        // ADD THIS - Navigation to Bus
        public Bus AssignedBus { get; set; }

        public List<Attendance> Attendances { get; set; }
        public List<Trip> Trips { get; set; }

        public Driver()
        {
            CreatedAt = DateTime.Now;
            Attendances = new List<Attendance>();
            Trips = new List<Trip>();
            Name = "";
            PhoneNumber = "";
            Address = "";
            LicenseNumber = "";
            User = new User();
            AssignedBus = new Bus();
        }
    }
}