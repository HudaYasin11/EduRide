using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class SubmitComplaintModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string ComplaintType { get; set; }

        [BindProperty]
        public int RouteId { get; set; }

        [BindProperty]
        public string BusNumber { get; set; }

        [BindProperty]
        public DateTime IncidentDate { get; set; }

        [BindProperty]
        public string Description { get; set; }

        public List<EduRideCode.Models.Route> Routes { get; set; } = new();
        public List<Bus> Buses { get; set; } = new();
        public List<RecentComplaint> RecentComplaints { get; set; } = new();
        public string UserInitials { get; set; } = "ST";

        public SubmitComplaintModel(EduRideDbContext context)
        {
            _context = context;
        }

        private string GetStudentInitials()
        {
            var name = HttpContext.Session.GetString("StudentName") ?? "";
            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "ST";
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int studentId = HttpContext.Session.GetInt32("StudentId") ?? 0;
            if (studentId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();
            IncidentDate = DateTime.Today;
            await ReloadPageDataAsync(studentId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Get student ID from session
            int studentId = HttpContext.Session.GetInt32("StudentId") ?? 0;

            if (studentId == 0)
            {
                TempData["ErrorMessage"] = "Please login as a student to submit a complaint.";
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();

            // Validation
            if (string.IsNullOrEmpty(ComplaintType))
            {
                TempData["ErrorMessage"] = "Please select a complaint type";
                await ReloadPageDataAsync(studentId);
                return Page();
            }

            if (RouteId <= 0 || !await _context.Routes.AnyAsync(r => r.RouteId == RouteId))
            {
                TempData["ErrorMessage"] = "Please select a valid route";
                await ReloadPageDataAsync(studentId);
                return Page();
            }

            if (string.IsNullOrEmpty(Description))
            {
                TempData["ErrorMessage"] = "Please enter a description";
                await ReloadPageDataAsync(studentId);
                return Page();
            }

            if (Description.Trim().Length < 10)
            {
                TempData["ErrorMessage"] = "Description must be at least 10 characters";
                await ReloadPageDataAsync(studentId);
                return Page();
            }

            if (IncidentDate > DateTime.Today)
            {
                TempData["ErrorMessage"] = "Incident date cannot be in the future";
                await ReloadPageDataAsync(studentId);
                return Page();
            }

            var complaint = new Complaint
            {
                StudentId = studentId,
                RouteId = RouteId,
                ComplaintType = ComplaintType,
                Description = Description.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.Now,
                AdminResponse = ""
            };

            // If bus number provided, find bus ID
            if (!string.IsNullOrEmpty(BusNumber))
            {
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusNumber == BusNumber.ToUpper());
                if (bus != null)
                {
                    complaint.BusId = bus.BusId;
                }
            }

            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"✅ Complaint submitted successfully! Your complaint ID: {complaint.ComplaintId}";

            await ReloadPageDataAsync(studentId);

            // Clear form
            ComplaintType = "";
            RouteId = 0;
            BusNumber = "";
            Description = "";
            IncidentDate = DateTime.Today;

            return Page();
        }

        private async Task ReloadPageDataAsync(int studentId)
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            Buses = await _context.Buses
                .Where(b => b.Status == "Active")
                .ToListAsync();

            await LoadRecentComplaints(studentId);
        }

        private async Task LoadRecentComplaints(int studentId)
        {
            if (studentId == 0)
            {
                RecentComplaints = new List<RecentComplaint>();
                return;
            }

            var recent = await _context.Complaints
                .Include(c => c.Route)
                .Include(c => c.Bus)
                .Where(c => c.StudentId == studentId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            RecentComplaints = recent.Select(c => new RecentComplaint
            {
                ComplaintId = c.ComplaintId,
                ComplaintType = c.ComplaintType ?? "",
                Description = c.Description ?? "",
                RouteName = c.Route?.RouteName ?? "N/A",
                BusNumber = c.Bus?.BusNumber ?? "N/A",
                Status = c.Status ?? "Pending",
                AdminResponse = c.AdminResponse ?? "",
                CreatedAt = c.CreatedAt
            }).ToList();
        }
    }

    public class RecentComplaint
    {
        public int ComplaintId { get; set; }
        public string ComplaintType { get; set; } = "";
        public string Description { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public string AdminResponse { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}