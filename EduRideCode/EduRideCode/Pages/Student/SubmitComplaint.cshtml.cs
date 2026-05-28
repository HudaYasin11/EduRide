using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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

            await LoadRecentComplaints(1);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // ========== BUSINESS LOGIC VALIDATIONS ==========

            // 1. Validate Complaint Type
            if (string.IsNullOrEmpty(ComplaintType))
            {
                TempData["ErrorMessage"] = "Please select a complaint type";
                return Page();
            }

            // 2. Validate Description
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

            if (Description.Length > 500)
            {
                TempData["ErrorMessage"] = "Description cannot exceed 500 characters";
                return Page();
            }

            // 3. Validate Incident Date
            if (IncidentDate > DateTime.Today)
            {
                TempData["ErrorMessage"] = "Incident date cannot be in the future";
                return Page();
            }

            // 4. Validate Bus Number format (if provided)
            if (!string.IsNullOrEmpty(BusNumber))
            {
                string busPattern = @"^BUS-\d{3}$";
                if (!Regex.IsMatch(BusNumber.ToUpper(), busPattern))
                {
                    TempData["ErrorMessage"] = "Invalid Bus Number format. Use BUS-XXX (e.g., BUS-101)";
                    return Page();
                }
            }

            // 5. Validate Route exists if selected
            if (RouteId > 0)
            {
                var routeExists = await _context.Routes.AnyAsync(r => r.RouteId == RouteId);
                if (!routeExists)
                {
                    TempData["ErrorMessage"] = "Selected route does not exist";
                    return Page();
                }
            }

            // ========== END VALIDATIONS ==========

            int studentId = 1; // TODO: Replace with session

            var complaint = new Complaint
            {
                StudentId = studentId,
                ComplaintType = ComplaintType,
                Description = Description.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.Now,
                AdminResponse = ""
            };

            // Set RouteId only if selected
            if (RouteId > 0)
            {
                complaint.RouteId = RouteId;
            }

            // Validate and set BusId if bus number provided
            if (!string.IsNullOrEmpty(BusNumber))
            {
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusNumber == BusNumber.ToUpper());

                if (bus != null)
                {
                    complaint.BusId = bus.BusId;
                }
                else
                {
                    TempData["ErrorMessage"] = $"Bus '{BusNumber}' not found in system";
                    return Page();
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