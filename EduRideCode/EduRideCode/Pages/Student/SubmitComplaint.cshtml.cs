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

        public List<EduRideCode.Models.Route> Routes { get; set; }
        public List<Bus> Buses { get; set; }
        public List<RecentComplaint> RecentComplaints { get; set; }

        public SubmitComplaintModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            Buses = await _context.Buses
                .Where(b => b.Status == "Active")
                .ToListAsync();

            IncidentDate = DateTime.Today;

            // Get student ID from session
            int studentId = HttpContext.Session.GetInt32("StudentId") ?? 0;
            await LoadRecentComplaints(studentId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validation
            if (string.IsNullOrEmpty(ComplaintType))
            {
                TempData["ErrorMessage"] = "Please select a complaint type";
                return Page();
            }

            if (string.IsNullOrEmpty(Description))
            {
                TempData["ErrorMessage"] = "Please enter a description";
                return Page();
            }

            if (Description.Trim().Length < 10)
            {
                TempData["ErrorMessage"] = "Description must be at least 10 characters";
                return Page();
            }

            if (IncidentDate > DateTime.Today)
            {
                TempData["ErrorMessage"] = "Incident date cannot be in the future";
                return Page();
            }

            // Get student ID from session
            int studentId = HttpContext.Session.GetInt32("StudentId") ?? 0;

            if (studentId == 0)
            {
                TempData["ErrorMessage"] = "Please login as a student to submit a complaint.";
                return RedirectToPage("/Account/Login");
            }

            var complaint = new Complaint
            {
                StudentId = studentId,
                RouteId = RouteId == 0 ? 0 : RouteId,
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

            // Reload form data
            Routes = await _context.Routes.Where(r => r.Status == "Active").ToListAsync();
            Buses = await _context.Buses.Where(b => b.Status == "Active").ToListAsync();
            await LoadRecentComplaints(studentId);

            // Clear form
            ComplaintType = null;
            RouteId = 0;
            BusNumber = null;
            Description = null;
            IncidentDate = DateTime.Today;

            return Page();
        }

        private async Task LoadRecentComplaints(int studentId)
        {
            if (studentId == 0)
            {
                RecentComplaints = new List<RecentComplaint>();
                return;
            }

            var recent = await _context.Complaints
                .Where(c => c.StudentId == studentId)
                .OrderByDescending(c => c.CreatedAt)
                .Take(3)
                .ToListAsync();

            RecentComplaints = recent.Select(c => new RecentComplaint
            {
                ComplaintId = c.ComplaintId,
                ComplaintType = c.ComplaintType,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            }).ToList();
        }
    }

    public class RecentComplaint
    {
        public int ComplaintId { get; set; }
        public string ComplaintType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}