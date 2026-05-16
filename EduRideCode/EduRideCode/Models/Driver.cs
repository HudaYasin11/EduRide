namespace EduRideCode.Models
{
    public class Driver
    {
        public int DriverId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int Age { get; set; }
        public string LicenseNumber { get; set; }
        public int AssignedBusId { get; set; }
        public decimal Salary { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Attendance> Attendances { get; set; }

        public Driver()
        {
            CreatedAt = DateTime.Now;
            Attendances = new List<Attendance>();
        }

        public Driver(string name, string email, string phone, int age)
        {
            Name = name;
            Email = email;
            PhoneNumber = phone;
            Age = age;
            CreatedAt = DateTime.Now;
            Attendances = new List<Attendance>();
        }

    }
}
