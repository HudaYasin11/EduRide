namespace EduRideCode.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int DriverId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; } 
        public string Remarks { get; set; }

        public Driver Driver { get; set; }

        public Attendance()
        {
            Date = DateTime.Now.Date;
            Status = "Present";
        }

        public Attendance(int driverId, DateTime checkIn)
        {
            DriverId = driverId;
            Date = checkIn.Date;
            CheckInTime = checkIn;
            Status = "Present";
        }
    }
}
