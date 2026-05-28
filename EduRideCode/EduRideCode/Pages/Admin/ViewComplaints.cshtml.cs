using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ViewComplaintsModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;

        public ViewComplaintsModel(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Complaint> Complaints { get; set; } = new List<Complaint>();
        public string FilterStatus { get; set; } = "";
        public string FilterType { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        // For response modal
        public int SelectedComplaintId { get; set; }
        public string SelectedComplaintDescription { get; set; } = "";
        public string SelectedComplaintType { get; set; } = "";
        public string SelectedStudentName { get; set; } = "";

        public async Task OnGetAsync(string status, string type, int? resolveId, int? viewId)
        {
            FilterStatus = status ?? "";
            FilterType = type ?? "";

            await LoadComplaintsAsync();

            // Handle Resolve
            if (resolveId.HasValue)
            {
                var complaint = await _context.Complaints.FindAsync(resolveId.Value);
                if (complaint != null && complaint.Status != "Resolved")
                {
                    complaint.Status = "Resolved";
                    complaint.ResolvedAt = DateTime.Now;
                    await _context.SaveChangesAsync();
                    _logger.Information($"Complaint #{complaint.ComplaintId} resolved");
                    SuccessMessage = "Complaint marked as resolved successfully";
                    await LoadComplaintsAsync();
                }
            }

            // Handle View Details
            if (viewId.HasValue)
            {
                var complaint = await _context.Complaints
                    .Include(c => c.Student)
                    .FirstOrDefaultAsync(c => c.ComplaintId == viewId.Value);

                if (complaint != null)
                {
                    SelectedComplaintId = complaint.ComplaintId;
                    SelectedComplaintDescription = complaint.Description ?? "";
                    SelectedComplaintType = complaint.ComplaintType ?? "";
                    SelectedStudentName = complaint.Student?.Name ?? "Unknown Student";
                }
            }
        }

        public async Task<IActionResult> OnPostRespondAsync(int complaintId, string response)
        {
            try
            {
                var complaint = await _context.Complaints.FindAsync(complaintId);
                if (complaint != null)
                {
                    complaint.AdminResponse = response;
                    if (complaint.Status == "Pending")
                    {
                        complaint.Status = "In Progress";
                    }
                    await _context.SaveChangesAsync();
                    _logger.Information($"Response added to complaint #{complaintId}");
                    SuccessMessage = "Response added successfully";
                }
                else
                {
                    ErrorMessage = "Complaint not found";
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding response to complaint");
                ErrorMessage = $"Error: {ex.Message}";
            }

            await LoadComplaintsAsync();
            return RedirectToPage(new { status = FilterStatus, type = FilterType });
        }

        public async Task<IActionResult> OnPostBulkResolveAsync(List<int> complaintIds)
        {
            try
            {
                int resolvedCount = 0;
                foreach (var id in complaintIds)
                {
                    var complaint = await _context.Complaints.FindAsync(id);
                    if (complaint != null && complaint.Status != "Resolved")
                    {
                        complaint.Status = "Resolved";
                        complaint.ResolvedAt = DateTime.Now;
                        resolvedCount++;
                    }
                }
                await _context.SaveChangesAsync();
                _logger.Information($"Bulk resolved {resolvedCount} complaints");
                SuccessMessage = $"{resolvedCount} complaints resolved successfully";
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in bulk resolve");
                ErrorMessage = $"Error: {ex.Message}";
            }

            await LoadComplaintsAsync();
            return RedirectToPage(new { status = FilterStatus, type = FilterType });
        }

        private async Task LoadComplaintsAsync()
        {
            var query = _context.Complaints
                .Include(c => c.Student)
                .Include(c => c.Route)
                .Include(c => c.Bus)
                .OrderByDescending(c => c.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(FilterStatus))
            {
                query = query.Where(c => c.Status == FilterStatus);
            }

            if (!string.IsNullOrEmpty(FilterType))
            {
                query = query.Where(c => c.ComplaintType == FilterType);
            }

            Complaints = await query.ToListAsync();
        }
    }
}