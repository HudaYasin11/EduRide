using EduRideCode.BL.Logging;
using EduRideCode.Models;
using EduRideCode.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManagePayModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;
        private readonly SalaryCalculator _salaryCalculator;

        public ManagePayModel(EduRideDbContext context, IAppLogger logger, SalaryCalculator salaryCalculator)
        {
            _context = context;
            _logger = logger;
            _salaryCalculator = salaryCalculator;
        }

        public List<Salary> Salaries { get; set; } = new List<Salary>();
        public List<EduRideCode.Models.Driver> Drivers { get; set; } = new List<EduRideCode.Models.Driver>();
        public List<Attendance> Attendances { get; set; } = new List<Attendance>();

        public int TotalDrivers { get; set; }
        public decimal TotalPayroll { get; set; }
        public int PaidDrivers { get; set; }
        public int PendingDrivers { get; set; }
        public string SelectedMonth { get; set; } = "";
        public string SelectedMonthName { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public int DriverId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public int Month { get; set; }
        public int Year { get; set; }

        public async Task<IActionResult> OnGetAsync(string month, int? editId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            SelectedMonth = string.IsNullOrEmpty(month) ? DateTime.Now.ToString("yyyy-MM") : month;
            SelectedMonthName = GetMonthName(SelectedMonth);

            await LoadAllDataAsync();

            if (editId.HasValue)
            {
                var salary = await _context.Salaries.FindAsync(editId.Value);
                if (salary != null)
                {
                    IsEdit = true;
                    EditId = salary.SalaryId;
                    DriverId = salary.DriverId;
                    Amount = salary.Amount;
                    Status = salary.Status;
                    Month = salary.Month;
                    Year = salary.Year;
                }
            }
            else
            {
                Month = int.Parse(SelectedMonth.Split('-')[1]);
                Year = int.Parse(SelectedMonth.Split('-')[0]);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int deleteId, string? month)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var salary = await _context.Salaries.FindAsync(deleteId);
            if (salary != null)
            {
                _context.Salaries.Remove(salary);
                await _context.SaveChangesAsync();
                _logger.Information($"Salary record #{salary.SalaryId} deleted");
            }
            return RedirectToPage(new { month });
        }

        public async Task<IActionResult> OnPostMarkPaidAsync(int markPaidId, string? month)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var salary = await _context.Salaries.FindAsync(markPaidId);
            if (salary != null && salary.Status != "Paid")
            {
                salary.Status = "Paid";
                salary.PaymentDate = DateTime.Now;
                await _context.SaveChangesAsync();
                _logger.Information($"Salary #{salary.SalaryId} marked as paid");
            }
            return RedirectToPage(new { month });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string isEditValue = Request.Form["IsEdit"].ToString();
                string editIdValue = Request.Form["EditId"].ToString();
                string driverIdValue = Request.Form["DriverId"].ToString();
                string amountValue = Request.Form["Amount"].ToString();
                string statusValue = Request.Form["Status"].ToString();
                string monthValue = Request.Form["Month"].ToString();
                string yearValue = Request.Form["Year"].ToString();

                IsEdit = isEditValue == "True";
                EditId = int.TryParse(editIdValue, out int parsedEditId) ? parsedEditId : 0;
                DriverId = int.TryParse(driverIdValue, out int parsedDriverId) ? parsedDriverId : 0;
                Amount = decimal.TryParse(amountValue, out decimal parsedAmount) ? parsedAmount : 0;
                Status = statusValue ?? "Pending";
                Month = int.TryParse(monthValue, out int parsedMonth) && parsedMonth is >= 1 and <= 12 ? parsedMonth : DateTime.Now.Month;
                Year = int.TryParse(yearValue, out int parsedYear) && parsedYear >= 2000 ? parsedYear : DateTime.Now.Year;
                SelectedMonth = $"{Year}-{Month:D2}";
                SelectedMonthName = GetMonthName(SelectedMonth);

                if (DriverId <= 0)
                {
                    ErrorMessage = "Please select a driver";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (Amount <= 0)
                {
                    ErrorMessage = "Salary amount must be greater than 0";
                    await LoadAllDataAsync();
                    return Page();
                }

                if (!IsEdit)
                {
                    var existingSalary = await _context.Salaries
                        .FirstOrDefaultAsync(s => s.DriverId == DriverId && s.Month == Month && s.Year == Year);

                    if (existingSalary != null)
                    {
                        ErrorMessage = "Salary record already exists for this driver in the selected month";
                        await LoadAllDataAsync();
                        return Page();
                    }
                }

                if (IsEdit)
                {
                    var salary = await _context.Salaries.FindAsync(EditId);
                    if (salary != null)
                    {
                        salary.DriverId = DriverId;
                        salary.Amount = Amount;
                        salary.Status = Status;
                        salary.Month = Month;
                        salary.Year = Year;
                        if (Status == "Paid")
                        {
                            salary.PaymentDate = DateTime.Now;
                        }
                        await _context.SaveChangesAsync();
                        _logger.Information($"Salary record #{salary.SalaryId} updated");
                    }
                }
                else
                {
                    var newSalary = new Salary
                    {
                        DriverId = DriverId,
                        Amount = Amount,
                        Status = Status,
                        Month = Month,
                        Year = Year,
                        PaymentDate = DateTime.Now
                    };
                    _context.Salaries.Add(newSalary);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Salary record for Driver #{DriverId} added for {Month}/{Year}");
                }

                return RedirectToPage(new { month = $"{Year}-{Month:D2}" });
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while saving salary");
                ErrorMessage = $"Database error: {ex.InnerException?.Message ?? ex.Message}";
                await LoadAllDataAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while saving salary");
                ErrorMessage = $"Error: {ex.Message}";
                await LoadAllDataAsync();
                return Page();
            }
        }

        private async Task LoadAllDataAsync()
        {
            int year = int.Parse(SelectedMonth.Split('-')[0]);
            int month = int.Parse(SelectedMonth.Split('-')[1]);

            Salaries = await _context.Salaries
                .Include(s => s.Driver)
                .Where(s => s.Month == month && s.Year == year)
                .OrderByDescending(s => s.SalaryId)
                .ToListAsync();

            Drivers = await _context.Drivers.ToListAsync();

            TotalDrivers = Drivers.Count;
            TotalPayroll = Salaries.Sum(s => s.Amount);
            PaidDrivers = Salaries.Count(s => s.Status == "Paid");
            PendingDrivers = Salaries.Count(s => s.Status == "Pending");
        }

        private string GetMonthName(string monthYear)
        {
            var parts = monthYear.Split('-');
            if (parts.Length != 2) return monthYear;

            int month = int.Parse(parts[1]);
            int year = int.Parse(parts[0]);

            string monthName = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
            return $"{monthName} {year}";
        }
    }
}