using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Admin
{
    public class ViewComplaintsModel : PageModel
    {
        public List<Complaint> Complaints { get; set; } = new();

        public void OnGet(string status, string type, int? resolveId)
        {
            LoadComplaints();

            // Handle Resolve
            if (resolveId.HasValue)
            {
                var complaint = Complaints.FirstOrDefault(c => c.Id == resolveId.Value);
                if (complaint != null)
                {
                    complaint.Status = "Resolved";
                    SaveComplaints();
                    LoadComplaints();
                }
            }

            // Apply filters
            if (!string.IsNullOrEmpty(status))
            {
                Complaints = Complaints.Where(c => c.Status == status).ToList();
            }

            if (!string.IsNullOrEmpty(type))
            {
                Complaints = Complaints.Where(c => c.Type == type).ToList();
            }
        }

        private void LoadComplaints()
        {
            Complaints = new List<Complaint>
            {
                new Complaint { Id = 1, StudentName = "Ali Raza", Route = "Route A", Type = "Bus Late", Description = "Bus was 25 minutes late today, causing me to miss my class", Status = "Pending", SubmittedDate = "2026-05-12" },
                new Complaint { Id = 2, StudentName = "Sara Khan", Route = "Route B", Type = "Overcrowded", Description = "Bus was extremely crowded, no seats available and people were standing", Status = "Pending", SubmittedDate = "2026-05-11" },
                new Complaint { Id = 3, StudentName = "Bilal Ahmed", Route = "Route C", Type = "Driver Behavior", Description = "Driver was rude and misbehaved with students", Status = "Resolved", SubmittedDate = "2026-05-10" },
                new Complaint { Id = 4, StudentName = "Fatima Zafar", Route = "Route A", Type = "Missed Stop", Description = "Driver missed my stop, I had to walk back", Status = "Pending", SubmittedDate = "2026-05-09" },
                new Complaint { Id = 5, StudentName = "Hamza Ali", Route = "Route D", Type = "Other", Description = "Air conditioning not working inside the bus", Status = "Resolved", SubmittedDate = "2026-05-08" }
            };
        }

        private void SaveComplaints()
        {
        }
    }

    public class Complaint
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = "";
        public string Route { get; set; } = "";
        public string Type { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
        public string SubmittedDate { get; set; } = "";
    
    }
}
