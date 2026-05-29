using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageDriversModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;

        public ManageDriversModel(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<EduRideCode.Models.Driver> Drivers { get; set; } = new List<EduRideCode.Models.Driver>();
        public List<Bus> Buses { get; set; } = new List<Bus>();

        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string LicenseNumber { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Address { get; set; } = "";
        public int AssignedBusId { get; set; }
        public decimal Salary { get; set; }
        public string Status { get; set; } = "Active";
        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        public async Task OnGetAsync(int? editId, int? deleteId)
        {
            await LoadDataAsync();

            if (deleteId.HasValue)
            {
                var driver = await _context.Drivers.FindAsync(deleteId.Value);
                if (driver != null)
                {
                    _context.Drivers.Remove(driver);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Driver {driver.Name} deleted");
                    SuccessMessage = $"Driver {driver.Name} deleted successfully";
                    await LoadDataAsync();
                }
            }

            if (editId.HasValue)
            {
                var driver = await _context.Drivers.FindAsync(editId.Value);
                if (driver != null)
                {
                    IsEdit = true;
                    EditId = driver.DriverId;
                    Name = driver.Name ?? "";
                    Age = driver.Age;
                    LicenseNumber = driver.LicenseNumber ?? "";
                    PhoneNumber = driver.PhoneNumber ?? "";
                    Address = driver.Address ?? "";
                    AssignedBusId = driver.AssignedBusId ?? 0;
                    Salary = driver.Salary;
                    Status = driver.Status ?? "Active";
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Get form values with null checks
                string isEditValue = Request.Form["IsEdit"].FirstOrDefault() ?? "False";
                string editIdValue = Request.Form["EditId"].FirstOrDefault() ?? "0";
                Name = Request.Form["Name"].FirstOrDefault() ?? "";
                Age = int.TryParse(Request.Form["Age"].FirstOrDefault(), out int age) ? age : 0;
                LicenseNumber = Request.Form["LicenseNumber"].FirstOrDefault() ?? "";
                PhoneNumber = Request.Form["PhoneNumber"].FirstOrDefault() ?? "";
                Address = Request.Form["Address"].FirstOrDefault() ?? "";
                AssignedBusId = int.TryParse(Request.Form["AssignedBusId"].FirstOrDefault(), out int busId) ? busId : 0;
                Salary = decimal.TryParse(Request.Form["Salary"].FirstOrDefault(), out decimal salary) ? salary : 0;
                Status = Request.Form["Status"].FirstOrDefault() ?? "Active";

                IsEdit = isEditValue == "True";
                EditId = int.TryParse(editIdValue, out int editId) ? editId : 0;

                // Validation
                if (string.IsNullOrWhiteSpace(Name))
                {
                    ErrorMessage = "Driver name is required";
                    await LoadDataAsync();
                    return Page();
                }

                if (Age < 21 || Age > 65)
                {
                    ErrorMessage = "Driver age must be between 21 and 65";
                    await LoadDataAsync();
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(LicenseNumber))
                {
                    ErrorMessage = "License number is required";
                    await LoadDataAsync();
                    return Page();
                }

                if (PhoneNumber.Length != 11 || !PhoneNumber.All(char.IsDigit))
                {
                    ErrorMessage = "Phone number must be 11 digits";
                    await LoadDataAsync();
                    return Page();
                }

                if (Salary <= 0)
                {
                    ErrorMessage = "Salary must be greater than 0";
                    await LoadDataAsync();
                    return Page();
                }

                // Check if AssignedBusId exists (if provided)
                if (AssignedBusId > 0)
                {
                    var busExists = await _context.Buses.AnyAsync(b => b.BusId == AssignedBusId);
                    if (!busExists)
                    {
                        ErrorMessage = $"Bus with ID {AssignedBusId} does not exist";
                        await LoadDataAsync();
                        return Page();
                    }
                }

                if (IsEdit)
                {
                    var driver = await _context.Drivers.FindAsync(EditId);
                    if (driver != null)
                    {
                        driver.Name = Name;
                        driver.Age = Age;
                        driver.LicenseNumber = LicenseNumber;
                        driver.PhoneNumber = PhoneNumber;
                        driver.Address = Address;
                        driver.AssignedBusId = AssignedBusId;
                        driver.Salary = Salary;
                        driver.Status = Status;
                        await _context.SaveChangesAsync();
                        _logger.Information($"Driver {driver.Name} updated");
                        SuccessMessage = $"Driver {driver.Name} updated successfully";
                    }
                }
                else
                {
                    var existingDriver = await _context.Drivers
                        .FirstOrDefaultAsync(d => d.LicenseNumber == LicenseNumber);

                    if (existingDriver != null)
                    {
                        ErrorMessage = "Driver with this license number already exists";
                        await LoadDataAsync();
                        return Page();
                    }

                    var newDriver = new EduRideCode.Models.Driver
                    {
                        Name = Name,
                        Age = Age,
                        LicenseNumber = LicenseNumber,
                        PhoneNumber = PhoneNumber,
                        Address = Address,
                        AssignedBusId = AssignedBusId,
                        Salary = Salary,
                        Status = Status,
                        CreatedAt = DateTime.Now,
                        UserId = 1  // Make sure this user exists
                    };

                    _context.Drivers.Add(newDriver);
                    int result = await _context.SaveChangesAsync();

                    if (result > 0)
                    {
                        _logger.Information($"Driver {newDriver.Name} added successfully");
                        SuccessMessage = $"Driver {newDriver.Name} added successfully";
                    }
                    else
                    {
                        ErrorMessage = "No changes were saved to the database";
                    }
                }

                await LoadDataAsync();

                // Clear form after successful add (only for new entries)
                if (!IsEdit && string.IsNullOrEmpty(ErrorMessage))
                {
                    Name = "";
                    Age = 0;
                    LicenseNumber = "";
                    PhoneNumber = "";
                    Address = "";
                    AssignedBusId = 0;
                    Salary = 0;
                    Status = "Active";
                }

                return Page();
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while saving driver");
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                ErrorMessage = $"Database error: {innerMessage}";

                // Check for specific foreign key errors
                if (innerMessage.Contains("AssignedBusId"))
                {
                    ErrorMessage = "The selected bus does not exist. Please select a valid bus.";
                }
                else if (innerMessage.Contains("UserId"))
                {
                    ErrorMessage = "User ID reference is invalid. Please contact administrator.";
                }

                await LoadDataAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while saving driver");
                ErrorMessage = $"Error: {ex.Message}";
                await LoadDataAsync();
                return Page();
            }
        }

        private async Task LoadDataAsync()
        {
            Drivers = await _context.Drivers.ToListAsync();
            Buses = await _context.Buses.ToListAsync();
        }
    }
}