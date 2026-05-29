namespace EduRideCode.Models
{
    public class Challan
    {
        public int ChallanId { get; set; }

        public string OffenderType { get; set; }

        public int OffenderId { get; set; }

        public int? BusId { get; set; }

        // NEW FK
        public int IssuedByAdminId { get; set; }

        public decimal Amount { get; set; }

        public string ViolationType { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? PaidDate { get; set; }

        public string? PaymentMethod { get; set; } 

        // Navigation
        public Bus Bus { get; set; }

        public Admin IssuedByAdmin { get; set; }

        public Challan()
        {
            Status = "Unpaid";

            IssueDate = DateTime.Now;

            DueDate = IssueDate.AddDays(14);
            PaymentMethod = null;
        }
    }
}