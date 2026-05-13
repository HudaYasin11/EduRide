using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Driver
{
    public class MarkAttendanceModel : PageModel
    {
        [BindProperty]
        public string SelectedStop { get; set; } = "";

        [BindProperty]
        public string AttendanceDate { get; set; } = "";

        [BindProperty]
        public List<StudentAttendance> Students { get; set; } = new();

        public string BusNumber { get; set; } = "BUS-101";
        public string RouteName { get; set; } = "University Line - North";
        public List<string> BusStops { get; set; } = new();
        public void OnGet()
        {
            AttendanceDate = DateTime.Now.ToString("yyyy-MM-dd");
            LoadDummyData();
        }

        public void OnPost()
        {
            LoadDummyData();
            // Process attendance
            var selectedStudents = Students.Where(s => s.IsSelected).ToList();
            // Save logic here (for GUI, just show message)
            TempData["Message"] = $"Attendance saved for {selectedStudents.Count} students!";
        }

        private void LoadDummyData()
        {
            BusStops = new List<string> { "Main Campus", "City Center", "North Town", "East Colony", "Westridge" };

            Students = new List<StudentAttendance>
            {
                new() { StudentId = "2024-CS-101", StudentName = "Ali Raza", BoardingStop = "Main Campus", IsSelected = true, Status = "Present" },
                new() { StudentId = "2024-CS-102", StudentName = "Sara Khan", BoardingStop = "City Center", IsSelected = true, Status = "Present" },
                new() { StudentId = "2024-CS-103", StudentName = "Ahmed Malik", BoardingStop = "North Town", IsSelected = false, Status = "Absent" },
                new() { StudentId = "2024-CS-104", StudentName = "Fatima Ali", BoardingStop = "East Colony", IsSelected = true, Status = "Present" },
                new() { StudentId = "2024-CS-105", StudentName = "Omar Hassan", BoardingStop = "Westridge", IsSelected = true, Status = "Late" }
            };
        }
    }

    public class StudentAttendance
    {
        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string BoardingStop { get; set; } = "";
        public bool IsSelected { get; set; }
        public string Status { get; set; } = "Present";
    }
}
    
