namespace EduRideCode.Models
{
    public class Complaint
    {
        public int ComplaintId { get; set; }
        public int? StudentId { get; set; }
        public int RouteId { get; set; }
        public int? BusId { get; set; }
        public string ComplaintType { get; set; } 
        public string Description { get; set; }
        public string Status { get; set; }  
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string AdminResponse { get; set; }

        public Student Student { get; set; }
        public Route Route { get; set; }
        public Bus Bus { get; set; }

        public Complaint()
        {
            Status = "Pending";
            CreatedAt = DateTime.Now;
        }

        public Complaint(int studentId, string complaintType, string description)
        {
            StudentId = studentId;
            ComplaintType = complaintType;
            Description = description;
            Status = "Pending";
            CreatedAt = DateTime.Now;
        }
    }
}
