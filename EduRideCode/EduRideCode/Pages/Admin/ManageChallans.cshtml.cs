using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageChallansModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;

        public ManageChallansModel(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Challan> Challans { get; set; } = new List<Challan>();
        public List<Bus> Buses { get; set; } = new List<Bus>();
        public List<EduRideCode.Models.Student> Students { get; set; } = new List<EduRideCode.Models.Student>();
        public List<EduRideCode.Models.Driver> Drivers { get; set; } = new List<EduRideCode.Models.Driver>();

        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string OffenderType { get; set; } = "";
        public int OffenderId { get; set; }
        public int BusId { get; set; }
        public decimal Amount { get; set; }
        public string ViolationType { get; set; } = "";
        public string Description { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? editId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadAllDataAsync();

            if (editId.HasValue)
            {
                var challan = await _context.Challans.FindAsync(editId.Value);
                if (challan != null)
                {
                    IsEdit = true;
                    EditId = challan.ChallanId;
                    OffenderType = challan.OffenderType ?? "";
                    OffenderId = challan.OffenderId;
                    BusId = challan.BusId ?? 0;
                    Amount = challan.Amount;
                    ViolationType = challan.ViolationType ?? "";
                    Description = challan.Description ?? "";
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int deleteId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var challan = await _context.Challans.FindAsync(deleteId);
            if (challan != null)
            {
                _context.Challans.Remove(challan);
                await _context.SaveChangesAsync();
                _logger.Information($"Challan #{challan.ChallanId} deleted");
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostMarkPaidAsync(int markPaidId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var challan = await _context.Challans.FindAsync(markPaidId);
            if (challan != null && challan.Status == "Unpaid")
            {
                challan.Status = "Paid";
                challan.PaidDate = DateTime.Now;
                challan.PaymentMethod = "Cash";
                await _context.SaveChangesAsync();
                _logger.Information($"Challan #{challan.ChallanId} marked as paid");
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int? adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string isEditValue = Request.Form["IsEdit"].ToString();
                string editIdValue = Request.Form["EditId"].ToString();
                string offenderTypeValue = Request.Form["OffenderType"].ToString();
                string offenderIdValue = Request.Form["OffenderId"].ToString();
                string busIdValue = Request.Form["BusId"].ToString();
                string amountValue = Request.Form["Amount"].ToString();
                string violationTypeValue = Request.Form["ViolationType"].ToString();
                string descriptionValue = Request.Form["Description"].ToString();

                IsEdit = isEditValue == "True";
                EditId = int.TryParse(editIdValue, out int parsedEditId) ? parsedEditId : 0;
                OffenderType = offenderTypeValue ?? "";
                OffenderId = int.TryParse(offenderIdValue, out int parsedOffenderId) ? parsedOffenderId : 0;
                BusId = int.TryParse(busIdValue, out int parsedBusId) ? parsedBusId : 0;
                Amount = decimal.TryParse(amountValue, out decimal parsedAmount) ? parsedAmount : 0;
                ViolationType = violationTypeValue ?? "";
                Description = descriptionValue ?? "";

                if (string.IsNullOrWhiteSpace(OffenderType))
                {
                    ErrorMessage = "Please select offender type";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (OffenderId <= 0)
                {
                    ErrorMessage = "Please enter valid offender ID";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (BusId <= 0)
                {
                    ErrorMessage = "Please select a bus";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (Amount <= 0)
                {
                    ErrorMessage = "Amount must be greater than 0";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(ViolationType))
                {
                    ErrorMessage = "Please enter violation type";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (IsEdit)
                {
                    var challan = await _context.Challans.FindAsync(EditId);
                    if (challan != null)
                    {
                        challan.OffenderType = OffenderType;
                        challan.OffenderId = OffenderId;
                        challan.BusId = BusId;
                        challan.Amount = Amount;
                        challan.ViolationType = ViolationType;
                        challan.Description = Description;
                        await _context.SaveChangesAsync();
                        _logger.Information($"Challan #{challan.ChallanId} updated");
                    }
                }
                else
                {
                    var newChallan = new Challan
                    {
                        OffenderType = OffenderType,
                        OffenderId = OffenderId,
                        BusId = BusId,
                        Amount = Amount,
                        ViolationType = ViolationType,
                        Description = Description,
                        Status = "Unpaid",
                        IssueDate = DateTime.Now,
                        DueDate = DateTime.Now.AddDays(14),
                        IssuedByAdminId = adminId.Value
                    };
                    _context.Challans.Add(newChallan);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Challan #{newChallan.ChallanId} issued for {Amount} PKR");
                }

                return RedirectToPage();
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while saving challan");
                ErrorMessage = $"Database error: {ex.InnerException?.Message ?? ex.Message}";
                await LoadAllDataAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while saving challan");
                ErrorMessage = $"Error: {ex.Message}";
                await LoadAllDataAsync();
                return Page();
            }
        }

        private async Task LoadAllDataAsync()
        {
            Challans = await _context.Challans
                .Include(c => c.Bus)
                .OrderByDescending(c => c.IssueDate)
                .ToListAsync();

            Buses = await _context.Buses.ToListAsync();
            Students = await _context.Students.ToListAsync();
            Drivers = await _context.Drivers.ToListAsync();
        }
    }
}