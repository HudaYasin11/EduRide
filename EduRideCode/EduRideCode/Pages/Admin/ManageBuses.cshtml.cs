using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageBusesModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;

        public ManageBusesModel(EduRideDbContext context, IAppLogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string BusNumber { get; set; } = "";
        public int Capacity { get; set; }
        public int TotalRouteTime { get; set; }
        public string ErrorMessage { get; set; } = "";

        public List<Bus> Buses { get; set; } = new List<Bus>();

        public async Task<IActionResult> OnGetAsync(int? editId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadBusesAsync();

            if (editId.HasValue)
            {
                var bus = await _context.Buses.FindAsync(editId.Value);
                if (bus != null)
                {
                    IsEdit = true;
                    EditId = bus.BusId;
                    BusNumber = bus.BusNumber ?? "";
                    Capacity = bus.Capacity;
                    TotalRouteTime = bus.TotalRouteTime;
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

            try
            {
                var bus = await _context.Buses.FindAsync(deleteId);
                if (bus != null)
                {
                    _context.Buses.Remove(bus);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Bus {bus.BusNumber} deleted");
                }
                return RedirectToPage();
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while deleting bus");
                ErrorMessage = $"Cannot delete bus because it is referenced by other records: {ex.InnerException?.Message ?? ex.Message}";
                await LoadBusesAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                // Safely parse form values
                string isEditValue = Request.Form["IsEdit"].ToString();
                string editIdValue = Request.Form["EditId"].ToString();
                string busNumberValue = Request.Form["BusNumber"].ToString();
                string capacityValue = Request.Form["Capacity"].ToString();
                string totalRouteTimeValue = Request.Form["TotalRouteTime"].ToString();

                IsEdit = isEditValue == "True";
                EditId = int.TryParse(editIdValue, out int parsedEditId) ? parsedEditId : 0;
                BusNumber = busNumberValue?.Trim() ?? "";
                Capacity = int.TryParse(capacityValue, out int parsedCap) ? parsedCap : 65;
                TotalRouteTime = int.TryParse(totalRouteTimeValue, out int parsedTime) ? parsedTime : 0;

                // Validation
                if (string.IsNullOrWhiteSpace(BusNumber))
                {
                    ErrorMessage = "Bus number is required";
                    await LoadBusesAsync();
                    return Page();
                }

                if (Capacity <= 0 || Capacity > 100)
                {
                    ErrorMessage = "Capacity must be between 1 and 100";
                    await LoadBusesAsync();
                    return Page();
                }

                if (TotalRouteTime <= 0)
                {
                    ErrorMessage = "Total route time must be greater than 0";
                    await LoadBusesAsync();
                    return Page();
                }

                if (IsEdit)
                {
                    var bus = await _context.Buses.FindAsync(EditId);
                    if (bus != null)
                    {
                        bus.BusNumber = BusNumber;
                        bus.Capacity = Capacity;
                        bus.TotalRouteTime = TotalRouteTime;
                        await _context.SaveChangesAsync();
                        _logger.Information($"Bus {bus.BusNumber} updated");
                    }
                }
                else
                {
                    // Check if bus number already exists
                    var existingBus = await _context.Buses.FirstOrDefaultAsync(b => b.BusNumber == BusNumber);
                    if (existingBus != null)
                    {
                        ErrorMessage = $"Bus number {BusNumber} already exists";
                        await LoadBusesAsync();
                        return Page();
                    }

                    // Pick an existing route (avoid hardcoded ID = 1)
                    var defaultRoute = await _context.Routes.FirstOrDefaultAsync();
                    if (defaultRoute == null)
                    {
                        ErrorMessage = "Please create at least one route before adding a bus.";
                        await LoadBusesAsync();
                        return Page();
                    }

                    var newBus = new Bus
                    {
                        BusNumber = BusNumber,
                        Capacity = Capacity,
                        CurrentOccupancy = 0,
                        Status = "Active",
                        TotalRouteTime = TotalRouteTime,
                        CreatedAt = DateTime.Now,
                        RouteId = defaultRoute.RouteId
                    };
                    _context.Buses.Add(newBus);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Bus {newBus.BusNumber} added");
                }

                return RedirectToPage();
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while saving bus");
                ErrorMessage = $"Database error: {ex.InnerException?.Message ?? ex.Message}";
                await LoadBusesAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while saving bus");
                ErrorMessage = $"Error: {ex.Message}";
                await LoadBusesAsync();
                return Page();
            }
        }

        private async Task LoadBusesAsync()
        {
            Buses = await _context.Buses.ToListAsync();
        }
    }
}