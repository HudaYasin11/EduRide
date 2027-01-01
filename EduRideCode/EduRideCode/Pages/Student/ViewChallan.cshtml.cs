using EduRideCode.BL;
using EduRideCode.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class ViewChallanModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly ChallanService _challanService;

        public List<ChallanDisplay> PendingChallans { get; set; } = new();
        public List<ChallanDisplay> PaidChallans { get; set; } = new();
        public decimal TotalPendingAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public string UserInitials { get; set; } = "ST";

        public ViewChallanModel(EduRideDbContext context, ChallanService challanService)
        {
            _context = context;
            _challanService = challanService;
        }

        private string GetStudentInitials()
        {
            var name = HttpContext.Session.GetString("StudentName") ?? "";
            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "ST";
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();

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
                    BusNumber = c.Bus?.BusNumber ?? "N/A",
                    PaymentMethod = c.PaymentMethod ?? "-"
                }).ToList();

            PaidChallans = allChallans
                .Where(c => c.Status == "Paid")
                .Select(c => new ChallanDisplay
                {
                    ChallanId = c.ChallanId,
                    ViolationType = c.ViolationType,
                    Amount = c.Amount,
                    IssueDate = c.IssueDate.ToString("dd-MMM-yyyy"),
                    DueDate = c.DueDate.ToString("dd-MMM-yyyy"),
                    PaidDate = c.PaidDate?.ToString("dd-MMM-yyyy") ?? "N/A",
                    Status = c.Status,
                    BusNumber = c.Bus?.BusNumber ?? "N/A",
                    PaymentMethod = c.PaymentMethod ?? "-"
                }).ToList();

            TotalPendingAmount = PendingChallans.Sum(c => c.Amount);
            TotalPaidAmount = PaidChallans.Sum(c => c.Amount);
            return Page();
        }

        public async Task<IActionResult> OnPostPayAsync(int challanId, string? paymentMethod)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var allowedMethods = new[] { "Credit Card", "JazzCash", "EasyPaisa", "Bank Transfer" };
            string method = allowedMethods.Contains(paymentMethod) ? paymentMethod! : "Bank Transfer";

            var challan = await _context.Challans.FindAsync(challanId);
            if (challan != null
                && challan.OffenderType == "Student"
                && challan.OffenderId == studentId.Value
                && challan.Status == "Unpaid")
            {
                if (await _challanService.PayChallan(challanId, method))
                {
                    TempData["SuccessMessage"] = $"Challan #{challanId} paid successfully via {method}!";
                }
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetDownloadSummaryAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var studentName = HttpContext.Session.GetString("StudentName") ?? "Student";
            var challans = await _context.Challans
                .Include(c => c.Bus)
                .Where(c => c.OffenderType == "Student" && c.OffenderId == studentId.Value)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A4, 36, 36, 36, 36);
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

            doc.Add(new Paragraph("EduRide - Student Challan Summary", titleFont));
            doc.Add(new Paragraph($"Student: {studentName}", normalFont));
            doc.Add(new Paragraph($"Generated: {System.DateTime.Now:dd-MMM-yyyy HH:mm}", normalFont));
            doc.Add(new Paragraph(" "));

            var table = new PdfPTable(6) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 10f, 22f, 16f, 16f, 16f, 20f });

            foreach (var h in new[] { "ID", "Violation", "Amount (PKR)", "Issued", "Status", "Payment" })
            {
                var cell = new PdfPCell(new Phrase(h, boldFont))
                {
                    BackgroundColor = new BaseColor(230, 235, 245),
                    Padding = 6
                };
                table.AddCell(cell);
            }

            foreach (var c in challans)
            {
                table.AddCell(new PdfPCell(new Phrase(c.ChallanId.ToString(), normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(c.ViolationType ?? "-", normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(c.Amount.ToString("N0"), normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(c.IssueDate.ToString("dd-MMM-yyyy"), normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(c.Status, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(c.PaymentMethod ?? "-", normalFont)) { Padding = 5 });
            }

            doc.Add(table);
            doc.Add(new Paragraph(" "));
            doc.Add(new Paragraph($"Total Pending: PKR {challans.Where(c => c.Status == "Unpaid").Sum(c => c.Amount):N0}", boldFont));
            doc.Add(new Paragraph($"Total Paid: PKR {challans.Where(c => c.Status == "Paid").Sum(c => c.Amount):N0}", boldFont));
            doc.Close();

            return File(stream.ToArray(), "application/pdf", $"Challan_Summary_{studentId.Value}.pdf");
        }

        public async Task<IActionResult> OnGetReceiptAsync(int challanId)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var challan = await _context.Challans
                .Include(c => c.Bus)
                .FirstOrDefaultAsync(c =>
                    c.ChallanId == challanId &&
                    c.OffenderType == "Student" &&
                    c.OffenderId == studentId.Value &&
                    c.Status == "Paid");

            if (challan == null)
            {
                return NotFound();
            }

            var studentName = HttpContext.Session.GetString("StudentName") ?? "Student";

            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A5, 36, 36, 36, 36);
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);

            doc.Add(new Paragraph("EduRide - Payment Receipt", titleFont));
            doc.Add(new Paragraph("----------------------------------------", normalFont));
            doc.Add(new Paragraph($"Receipt / Challan ID: #{challan.ChallanId}", boldFont));
            doc.Add(new Paragraph($"Student: {studentName}", normalFont));
            doc.Add(new Paragraph($"Bus: {challan.Bus?.BusNumber ?? "N/A"}", normalFont));
            doc.Add(new Paragraph($"Violation: {challan.ViolationType}", normalFont));
            doc.Add(new Paragraph($"Amount Paid: PKR {challan.Amount:N0}", boldFont));
            doc.Add(new Paragraph($"Payment Method: {challan.PaymentMethod ?? "N/A"}", normalFont));
            doc.Add(new Paragraph($"Issue Date: {challan.IssueDate:dd-MMM-yyyy}", normalFont));
            doc.Add(new Paragraph($"Paid Date: {challan.PaidDate?.ToString("dd-MMM-yyyy HH:mm") ?? "N/A"}", normalFont));
            doc.Add(new Paragraph($"Status: PAID", boldFont));
            doc.Close();

            return File(stream.ToArray(), "application/pdf", $"Challan_Receipt_{challan.ChallanId}.pdf");
        }
    }

    public class ChallanDisplay
    {
        public int ChallanId { get; set; }
        public string ViolationType { get; set; } = "";
        public decimal Amount { get; set; }
        public string IssueDate { get; set; } = "";
        public string DueDate { get; set; } = "";
        public string PaidDate { get; set; } = "";
        public string Status { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string PaymentMethod { get; set; } = "-";
    }
}