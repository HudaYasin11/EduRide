using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Driver
{
    public class UpdateOccupancyModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private int _driverId;  

        public UpdateOccupancyModel(EduRideDbContext context)
        {
            _context = context;
        }

        public string DriverName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string Shift { get; set; } = "";
        public int CurrentOccupancy { get; set; }
        public int Capacity { get; set; }
        public int AvailableSeats { get; set; }
        public string OccupancyStatus { get; set; } = "";
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public List<StopOccupancy> Stops { get; set; } = new List<StopOccupancy>();

        public async Task<IActionResult> OnGetAsync()
        {
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadAllData();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _driverId = HttpContext.Session.GetInt32("DriverId") ?? 0;

            if (_driverId == 0)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string action = Request.Form["Action"].ToString();
                string stopId = Request.Form["StopId"].ToString();
                string boardedValue = Request.Form["BoardedCount"].ToString();

                if (action == "updateoccupancy")
                {
                    if (!int.TryParse(boardedValue, out int boarded))
                    {
                        ErrorMessage = "Please enter a valid passenger count.";
                        await LoadAllData();
                        return Page();
                    }
                    int stopSequence = int.TryParse(stopId, out int parsedStop) ? parsedStop : 0;

                    var stopValues = LoadStopValues();
                    stopValues[stopSequence] = boarded;
                    SaveStopValues(stopValues);

                    var bus = await GetDriverBusAsync();
                    if (bus == null)
                    {
                        ErrorMessage = "No bus assigned to you";
                        await LoadAllData();
                        return Page();
                    }

                    int newOccupancy = bus.CurrentOccupancy + boarded;

                    if (newOccupancy < 0)
                    {
                        ErrorMessage = $"Cannot subtract {Math.Abs(boarded)} passengers. Only {bus.CurrentOccupancy} on board!";
                        await LoadAllData();
                        return Page();
                    }

                    if (newOccupancy > bus.Capacity)
                    {
                        ErrorMessage = $"Cannot add {boarded} passengers. Only {bus.Capacity - bus.CurrentOccupancy} seats available!";
                        await LoadAllData();
                        return Page();
                    }

                    bus.CurrentOccupancy = newOccupancy;

                    if (newOccupancy >= bus.Capacity)
                    {
                        bus.Status = "Full";
                    }
                    else if (newOccupancy >= bus.Capacity - 10)
                    {
                        bus.Status = "Almost Full";
                    }
                    else
                    {
                        bus.Status = "Active";
                    }

                    await _context.SaveChangesAsync();

                    if (boarded > 0)
                    {
                        SuccessMessage = $"Added {boarded} passengers at stop {stopSequence}. Total: {newOccupancy}/{bus.Capacity}";
                    }
                    else if (boarded < 0)
                    {
                        SuccessMessage = $"{Math.Abs(boarded)} passengers got off at stop {stopSequence}. Total: {newOccupancy}/{bus.Capacity}";
                    }
                }

                await LoadAllData();
                return Page();
            }
            catch (DbUpdateException ex)
            {
                ErrorMessage = "Database error: " + (ex.InnerException?.Message ?? ex.Message);
                await LoadAllData();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                await LoadAllData();
                return Page();
            }
        }

        private async Task LoadAllData()
        {
            await LoadDriverInfo();
            await LoadBusInfo();
            await LoadStops();
        }

        private async Task LoadDriverInfo()
        {
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == _driverId);

            if (driver != null)
            {
                DriverName = driver.Name ?? "Unknown";
            }
            else
            {
                DriverName = "Driver Not Found";
            }
        }

        private async Task<Bus?> GetDriverBusAsync()
        {
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.DriverId == _driverId);

            if (driver == null)
            {
                return null;
            }

            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.BusId == driver.AssignedBusId);

            return bus;
        }

        private async Task LoadBusInfo()
        {
            var bus = await GetDriverBusAsync();

            if (bus != null)
            {
                BusNumber = bus.BusNumber ?? "N/A";
                CurrentOccupancy = bus.CurrentOccupancy;
                Capacity = bus.Capacity;
                AvailableSeats = Capacity - CurrentOccupancy;

                if (AvailableSeats <= 0)
                {
                    OccupancyStatus = "Full";
                }
                else if (AvailableSeats <= 5)
                {
                    OccupancyStatus = "Almost Full";
                }
                else if (AvailableSeats <= 15)
                {
                    OccupancyStatus = "Limited Seats";
                }
                else
                {
                    OccupancyStatus = "Available";
                }

                var route = await _context.Routes
                    .FirstOrDefaultAsync(r => r.RouteId == bus.RouteId);

                if (route != null)
                {
                    RouteName = route.RouteName ?? "N/A";
                    Shift = route.Shift ?? "N/A";
                }
                else
                {
                    RouteName = "No Route";
                    Shift = "N/A";
                }
            }
            else
            {
                BusNumber = "No Bus Assigned";
                Capacity = 0;
                CurrentOccupancy = 0;
                AvailableSeats = 0;
                OccupancyStatus = "N/A";
                RouteName = "N/A";
                Shift = "N/A";
            }
        }

        private async Task LoadStops()
        {
            var bus = await GetDriverBusAsync();

            if (bus != null)
            {
                var routeStops = await _context.RouteStops
                    .Include(rs => rs.Stop)
                    .Where(rs => rs.RouteId == bus.RouteId)
                    .OrderBy(rs => rs.StopOrder)
                    .ToListAsync();

                var stopValues = LoadStopValues();

                Stops = new List<StopOccupancy>();
                int sequence = 1;

                foreach (var rs in routeStops)
                {
                    var stop = new StopOccupancy
                    {
                        Sequence = sequence,
                        StopId = rs.StopId,
                        StopName = rs.Stop?.StopName ?? "Unknown Stop",
                        Location = rs.Stop?.Location ?? "",
                        BoardedCount = stopValues.ContainsKey(sequence) ? stopValues[sequence] : 0
                    };
                    Stops.Add(stop);
                    sequence++;
                }
            }
        }

        private Dictionary<int, int> LoadStopValues()
        {
            if (TempData.Peek("StopValuesJson") is string json && !string.IsNullOrEmpty(json))
            {
                try
                {
                    return System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(json)
                        ?? new Dictionary<int, int>();
                }
                catch
                {
                    return new Dictionary<int, int>();
                }
            }
            return new Dictionary<int, int>();
        }

        private void SaveStopValues(Dictionary<int, int> stopValues)
        {
            TempData["StopValuesJson"] = System.Text.Json.JsonSerializer.Serialize(stopValues);
        }
    }

    public class StopOccupancy
    {
        public int Sequence { get; set; }
        public int StopId { get; set; }
        public string StopName { get; set; } = "";
        public string Location { get; set; } = "";
        public int BoardedCount { get; set; }
    }
}