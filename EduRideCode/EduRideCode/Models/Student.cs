namespace EduRideCode.Models
{
    public class Student
    {
        public int StudentId { get; set; }

     
        public int UserId { get; set; }

        public string Name { get; set; }

        public string RegistrationNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public int? RouteId { get; set; }

        public DateTime CreatedAt { get; set; }

        public User User { get; set; }

        public Route Route { get; set; }

        public List<Complaint> Complaints { get; set; }

        public List<Challan> Challans { get; set; }

        public Student()
        {
            CreatedAt = DateTime.Now;

            Complaints = new List<Complaint>();

            Challans = new List<Challan>();
        }
    }
}