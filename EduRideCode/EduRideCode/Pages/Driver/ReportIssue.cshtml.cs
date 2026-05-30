using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class ReportIssueModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private int _driverId;  // Will get from session

        public ReportIssueModel(EduRideDbContext context)
        {
            _context = context;
        }

        // Display properties
        public string DriverName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        // List of previous issues reported
        public List<Complaint> IssueHistory { get; set; } = new List<Complaint>();

        public async Task<IActionResult> OnGetAsync()
        {
            // Get DriverId from session
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadDriverInfo();
            await LoadIssueHistory();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Get DriverId from session
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string issueType = Request.Form["IssueType"].ToString();
                string description = Request.Form["Description"].ToString();
                string severity = Request.Form["Severity"].ToString();

                if (string.IsNullOrEmpty(issueType))
                {
                    ErrorMessage = "Please select an issue category";
                    await LoadDriverInfo();
                    await LoadIssueHistory();
                    return Page();
                }

                if (string.IsNullOrEmpty(description))
                {
                    ErrorMessage = "Please enter a description";
                    await LoadDriverInfo();
                    await LoadIssueHistory();
                    return Page();
                }

                if (description.Length > 500)
                {
                    ErrorMessage = "Description cannot exceed 500 characters";
                    await LoadDriverInfo();
                    await LoadIssueHistory();
                    return Page();
                }

                // Get driver info
                var driver = await _context.Drivers
                    .FirstOrDefaultAsync(d => d.DriverId == _driverId);

                if (driver == null)
                {
                    ErrorMessage = "Driver not found";
                    await LoadDriverInfo();
                    await LoadIssueHistory();
                    return Page();
                }

                // Get bus info
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                int busId = bus != null ? bus.BusId : 0;
                int routeId = bus != null ? bus.RouteId : 0;

                // Create complaint record (StudentId = null for driver-reported issues)
                Complaint newComplaint = new Complaint
                {
                    StudentId = null,
                    RouteId = routeId,
                    BusId = busId,
                    ComplaintType = issueType,
                    Description = description + " [Severity: " + severity + "] [Reported by Driver: " + driver.Name + "]",
                    Status = "Pending",
                    CreatedAt = DateTime.Now,
                    ResolvedAt = null,
                    AdminResponse = ""
                };

                _context.Complaints.Add(newComplaint);
                await _context.SaveChangesAsync();

                SuccessMessage = $"Issue reported successfully! Reference ID: {newComplaint.ComplaintId}";

                await LoadDriverInfo();
                await LoadIssueHistory();
                return Page();
            }
            catch (DbUpdateException ex)
            {
                ErrorMessage = "Database error: " + (ex.InnerException?.Message ?? ex.Message);
                await LoadDriverInfo();
                await LoadIssueHistory();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                await LoadDriverInfo();
                await LoadIssueHistory();
                return Page();
            }
        }

        private async Task LoadDriverInfo()
        {
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == _driverId);

            if (driver != null)
            {
                DriverName = driver.Name ?? "Unknown";

                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                if (bus != null)
                {
                    BusNumber = bus.BusNumber ?? "N/A";

                    var route = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                    if (route != null)
                    {
                        RouteName = route.RouteName ?? "N/A";
                    }
                    else
                    {
                        RouteName = "No Route";
                    }
                }
                else
                {
                    BusNumber = "No Bus Assigned";
                    RouteName = "N/A";
                }
            }
            else
            {
                DriverName = "Driver Not Found";
                BusNumber = "N/A";
                RouteName = "N/A";
            }
        }

        private async Task LoadIssueHistory()
        {
            // Get driver's bus
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == _driverId);

            if (driver != null)
            {
                var bus = await _context.Buses
                    .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

                if (bus != null)
                {
                    // Get complaints related to this bus
                    IssueHistory = await _context.Complaints
                        .Where(c => c.BusId == bus.BusId)
                        .OrderByDescending(c => c.CreatedAt)
                        .Take(10)
                        .ToListAsync();
                }
            }
        }
    }
}