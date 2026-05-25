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

        public async Task OnGetAsync(int? editId, int? deleteId)
        {
            await LoadBusesAsync();

            if (deleteId.HasValue)
            {
                var bus = await _context.Buses.FindAsync(deleteId.Value);
                if (bus != null)
                {
                    _context.Buses.Remove(bus);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Bus {bus.BusNumber} deleted");
                    await LoadBusesAsync();
                }
            }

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
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Safely parse form values
                string isEditValue = Request.Form["IsEdit"].ToString();
                string editIdValue = Request.Form["EditId"].ToString();
                string busNumberValue = Request.Form["BusNumber"].ToString();
                string capacityValue = Request.Form["Capacity"].ToString();
                string totalRouteTimeValue = Request.Form["TotalRouteTime"].ToString();

                IsEdit = isEditValue == "True";
                EditId = string.IsNullOrEmpty(editIdValue) ? 0 : int.Parse(editIdValue);
                BusNumber = busNumberValue ?? "";
                Capacity = string.IsNullOrEmpty(capacityValue) ? 65 : int.Parse(capacityValue);
                TotalRouteTime = string.IsNullOrEmpty(totalRouteTimeValue) ? 0 : int.Parse(totalRouteTimeValue);

                // Validation
                if (string.IsNullOrWhiteSpace(BusNumber))
                {
                    ErrorMessage = "Bus number is required";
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

                    // Get a default route ID
                    int defaultRouteId = 1;
                    var defaultRoute = await _context.Routes.FirstOrDefaultAsync();
                    if (defaultRoute != null)
                    {
                        defaultRouteId = defaultRoute.RouteId;
                    }

                    var newBus = new Bus
                    {
                        BusNumber = BusNumber,
                        Capacity = Capacity,
                        CurrentOccupancy = 0,
                        Status = "Active",
                        TotalRouteTime = TotalRouteTime,
                        CreatedAt = DateTime.Now,
                        RouteId = defaultRouteId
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