namespace EduRideCode.Models
{
    public class Driver
    {
        public int DriverId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public string LicenseNumber { get; set; }
        public decimal Salary { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? AssignedBusId { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public User User { get; set; }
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
            Status = "Active";
        }
    }
}