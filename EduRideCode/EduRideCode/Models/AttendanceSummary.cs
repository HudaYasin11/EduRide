namespace EduRideCode.Models
{
    public class AttendanceSummary //added for the report genrator
    {
        public int DriverId { get; set; }

        public string DriverName { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public int PresentDays { get; set; }

        public int LateDays { get; set; }

        public int AbsentDays { get; set; }

        public int TotalWorkingDays { get; set; }

        public int AttendancePercentage { get; set; }

        // Constructor
        public AttendanceSummary()
        {
            DriverName = "";
            PresentDays = 0;
            LateDays = 0;
            AbsentDays = 0;
            TotalWorkingDays = 0;
            AttendancePercentage = 0;
        }

        // Get formatted summary text
        public string GetSummaryText()
        {
            return "Driver: " + DriverName +
                   " | Present: " + PresentDays +
                   " | Late: " + LateDays +
                   " | Absent: " + AbsentDays +
                   " | Percentage: " + AttendancePercentage + "%";
        }
    }
}

