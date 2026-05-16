namespace EduRideCode.Models
{
    public class Salary
    {
        public int SalaryId { get; set; }
        public int DriverId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }  
        public DateTime PaymentDate { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public Driver Driver { get; set; }

        public Salary()
        {
            Status = "Pending";
            PaymentDate = DateTime.Now;
        }

        public Salary(int driverId, decimal amount, int month, int year)
        {
            DriverId = driverId;
            Amount = amount;
            Month = month;
            Year = year;
            Status = "Pending";
            PaymentDate = DateTime.Now;
        }
    }
}
