using EduRideCode.BL;
using EduRideCode.BL.Logging;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EduRideCode.Pages.Admin
{
    public class ManageRoutesModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly IAppLogger _logger;
        private readonly RouteFinder _routeFinder;

        public ManageRoutesModel(EduRideDbContext context, IAppLogger logger, RouteFinder routeFinder)
        {
            _context = context;
            _logger = logger;
            _routeFinder = routeFinder;
        }

        public List<EduRideCode.Models.Route> Routes { get; set; } = new List<EduRideCode.Models.Route>();
        public List<Bus> Buses { get; set; } = new List<Bus>();

        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string RouteNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string Shift { get; set; } = "";
        public int TotalTime { get; set; }
        public int NumberOfStops { get; set; }
        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(int? editId)
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            await LoadDataAsync();

            if (editId.HasValue)
            {
                var route = await _context.Routes.FindAsync(editId.Value);
                if (route != null)
                {
                    IsEdit = true;
                    EditId = route.RouteId;
                    RouteNumber = route.RouteNumber ?? "";
                    RouteName = route.RouteName ?? "";
                    Shift = route.Shift ?? "";
                    TotalTime = route.TotalTime;
                    NumberOfStops = route.NumberOfStops;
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
                var route = await _context.Routes.FindAsync(deleteId);
                if (route != null)
                {
                    _context.Routes.Remove(route);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Route {route.RouteNumber} deleted");
                    SuccessMessage = $"Route {route.RouteNumber} deleted successfully";
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while deleting route");
                ErrorMessage = $"Cannot delete route because it is referenced by other records: {ex.InnerException?.Message ?? ex.Message}";
            }

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string isEditValue = Request.Form["IsEdit"].FirstOrDefault() ?? "False";
                string editIdValue = Request.Form["EditId"].FirstOrDefault() ?? "0";
                RouteNumber = Request.Form["RouteNumber"].FirstOrDefault() ?? "";
                RouteName = Request.Form["RouteName"].FirstOrDefault() ?? "";
                Shift = Request.Form["Shift"].FirstOrDefault() ?? "";
                TotalTime = int.TryParse(Request.Form["TotalTime"].FirstOrDefault(), out int totalTime) ? totalTime : 0;
                NumberOfStops = int.TryParse(Request.Form["NumberOfStops"].FirstOrDefault(), out int stops) ? stops : 0;

                IsEdit = isEditValue == "True";
                EditId = int.TryParse(editIdValue, out int editId) ? editId : 0;

                // Validation
                if (string.IsNullOrWhiteSpace(RouteNumber))
                {
                    ErrorMessage = "Route number is required";
                    await LoadDataAsync();
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(RouteName))
                {
                    ErrorMessage = "Route name is required";
                    await LoadDataAsync();
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(Shift))
                {
                    ErrorMessage = "Shift is required (Morning/Evening)";
                    await LoadDataAsync();
                    return Page();
                }

                if (TotalTime <= 0)
                {
                    ErrorMessage = "Total time must be greater than 0";
                    await LoadDataAsync();
                    return Page();
                }

                if (NumberOfStops <= 0)
                {
                    ErrorMessage = "Number of stops must be greater than 0";
                    await LoadDataAsync();
                    return Page();
                }

                if (IsEdit)
                {
                    var route = await _context.Routes.FindAsync(EditId);
                    if (route != null)
                    {
                        route.RouteNumber = RouteNumber;
                        route.RouteName = RouteName;
                        route.Shift = Shift;
                        route.TotalTime = TotalTime;
                        route.NumberOfStops = NumberOfStops;
                        await _context.SaveChangesAsync();
                        _logger.Information($"Route {route.RouteNumber} updated");
                        SuccessMessage = $"Route {route.RouteNumber} updated successfully";
                    }
                }
                else
                {
                    var existingRoute = await _context.Routes
                        .FirstOrDefaultAsync(r => r.RouteNumber == RouteNumber);

                    if (existingRoute != null)
                    {
                        ErrorMessage = "Route number already exists";
                        await LoadDataAsync();
                        return Page();
                    }

                    var newRoute = new EduRideCode.Models.Route
                    {
                        RouteNumber = RouteNumber,
                        RouteName = RouteName,
                        Shift = Shift,
                        TotalTime = TotalTime,
                        NumberOfStops = NumberOfStops,
                        Status = "Active"
                    };
                    _context.Routes.Add(newRoute);
                    await _context.SaveChangesAsync();
                    _logger.Information($"Route {newRoute.RouteNumber} added");
                    SuccessMessage = $"Route {newRoute.RouteNumber} added successfully";
                }

                await LoadDataAsync();

                if (!IsEdit && string.IsNullOrEmpty(ErrorMessage))
                {
                    RouteNumber = "";
                    RouteName = "";
                    Shift = "";
                    TotalTime = 0;
                    NumberOfStops = 0;
                }

                return Page();
            }
            catch (DbUpdateException ex)
            {
                _logger.Error(ex, "Database error while saving route");
                ErrorMessage = $"Database error: {ex.InnerException?.Message ?? ex.Message}";
                await LoadDataAsync();
                return Page();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error while saving route");
                ErrorMessage = $"Error: {ex.Message}";
                await LoadDataAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostMergeAsync()
        {
            int? adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            try
            {
                string route1IdValue = Request.Form["Route1Id"].FirstOrDefault() ?? "0";
                string route2IdValue = Request.Form["Route2Id"].FirstOrDefault() ?? "0";

                int route1Id = int.TryParse(route1IdValue, out int r1) ? r1 : 0;
                int route2Id = int.TryParse(route2IdValue, out int r2) ? r2 : 0;

                if (route1Id == 0 || route2Id == 0)
                {
                    ErrorMessage = "Please select both routes to merge";
                    await LoadDataAsync();
                    return Page();
                }

                if (route1Id == route2Id)
                {
                    ErrorMessage = "Cannot merge a route with itself";
                    await LoadDataAsync();
                    return Page();
                }

                var route1 = await _context.Routes
                    .Include(r => r.Stops)
                    .FirstOrDefaultAsync(r => r.RouteId == route1Id);
                var route2 = await _context.Routes
                    .Include(r => r.Stops)
                    .FirstOrDefaultAsync(r => r.RouteId == route2Id);

                if (route1 == null || route2 == null)
                {
                    ErrorMessage = "Selected routes not found";
                    await LoadDataAsync();
                    return Page();
                }

                if (route1.Shift != route2.Shift)
                {
                    ErrorMessage = "Cannot merge routes with different shifts";
                    await LoadDataAsync();
                    return Page();
                }

                var mergedRoute = _routeFinder.MergeRoutes(route1, route2, adminId.Value);
                if (mergedRoute == null)
                {
                    ErrorMessage = "Unable to merge the selected routes.";
                    await LoadDataAsync();
                    return Page();
                }

                // Clear detached RouteStop references before inserting merged route to avoid duplicate key tracking
                var originalStops = mergedRoute.Stops?.ToList() ?? new List<RouteStop>();
                mergedRoute.Stops = new List<RouteStop>();
                mergedRoute.NumberOfStops = originalStops.Count;
                mergedRoute.TotalTime = route1.TotalTime + route2.TotalTime;

                _context.Routes.Add(mergedRoute);
                route1.Status = "Merged";
                route2.Status = "Merged";
                await _context.SaveChangesAsync();

                // Recreate RouteStop rows pointing to the new merged route
                int order = 1;
                foreach (var stop in originalStops)
                {
                    _context.RouteStops.Add(new RouteStop
                    {
                        RouteId = mergedRoute.RouteId,
                        StopId = stop.StopId,
                        StopOrder = order++,
                        DistanceFromPrevious = stop.DistanceFromPrevious,
                        EstimatedTimeMinutes = stop.EstimatedTimeMinutes
                    });
                }

                var mergeHistory = _routeFinder.CreateMergeHistory(route1.RouteId, route2.RouteId, mergedRoute.RouteId, adminId.Value);
                _context.RouteMergeHistories.Add(mergeHistory);
                await _context.SaveChangesAsync();

                _logger.Information($"Routes {route1.RouteNumber} and {route2.RouteNumber} merged into {mergedRoute.RouteNumber}");
                SuccessMessage = $"Routes '{route1.RouteNumber}' and '{route2.RouteNumber}' merged successfully into '{mergedRoute.RouteNumber}'";

                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error during route merge");
                ErrorMessage = $"Merge error: {ex.Message}";
                await LoadDataAsync();
            }
            return Page();
        }

        private async Task LoadDataAsync()
        {
            Routes = await _context.Routes.OrderBy(r => r.RouteId).ToListAsync();
            Buses = await _context.Buses.ToListAsync();
        }
    }
}