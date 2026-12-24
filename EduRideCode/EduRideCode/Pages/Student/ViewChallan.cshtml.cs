using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class ViewChallanModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public List<ChallanDisplay> PendingChallans { get; set; }
        public List<ChallanDisplay> PaidChallans { get; set; }
        public decimal TotalPendingAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }

        public ViewChallanModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Get ONLY the logged-in student's challans
            var allChallans = await _context.Challans
                .Include(c => c.Bus)
                .Where(c => c.OffenderType == "Student" && c.OffenderId == studentId.Value)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            PendingChallans = allChallans
                .Where(c => c.Status == "Unpaid")
                .Select(c => new ChallanDisplay
                {
                    ChallanId = c.ChallanId,
                    ViolationType = c.ViolationType,
                    Amount = c.Amount,
                    IssueDate = c.IssueDate.ToString("dd-MMM-yyyy"),
                    DueDate = c.DueDate.ToString("dd-MMM-yyyy"),
                    Status = c.Status,
                    BusNumber = c.Bus?.BusNumber ?? "N/A"
                }).ToList();

            PaidChallans = allChallans
                .Where(c => c.Status == "Paid")
                .Select(c => new ChallanDisplay
                {
                    ChallanId = c.ChallanId,
                    ViolationType = c.ViolationType,
                    Amount = c.Amount,
                    IssueDate = c.IssueDate.ToString("dd-MMM-yyyy"),
                    PaidDate = c.PaidDate?.ToString("dd-MMM-yyyy") ?? "N/A",
                    Status = c.Status,
                    BusNumber = c.Bus?.BusNumber ?? "N/A"
                }).ToList();

            TotalPendingAmount = PendingChallans.Sum(c => c.Amount);
            TotalPaidAmount = PaidChallans.Sum(c => c.Amount);
            return Page();
        }

        public async Task<IActionResult> OnPostPayAsync(int challanId)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var challan = await _context.Challans.FindAsync(challanId);
            if (challan != null
                && challan.OffenderType == "Student"
                && challan.OffenderId == studentId.Value
                && challan.Status == "Unpaid")
            {
                challan.Status = "Paid";
                challan.PaidDate = System.DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Challan #{challanId} paid successfully!";
            }

            return RedirectToPage();
        }
    }

    public class ChallanDisplay
    {
        public int ChallanId { get; set; }
        public string ViolationType { get; set; }
        public decimal Amount { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }
        public string PaidDate { get; set; }
        public string Status { get; set; }
        public string BusNumber { get; set; }
    }
}