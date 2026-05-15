namespace EduRideCode.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string RegistrationNumber { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Complaint> Complaints { get; set; }
        public List<Challan> Challans { get; set; }

        public Student()
        {
            CreatedAt = DateTime.Now;
            Complaints = new List<Complaint>();
            Challans = new List<Challan>();
        }

        public Student(string name, string email, string regNumber)
        {
            Name = name;
            Email = email;
            RegistrationNumber = regNumber;
            CreatedAt = DateTime.Now;
            Complaints = new List<Complaint>();
            Challans = new List<Challan>();


        }
    }
}
