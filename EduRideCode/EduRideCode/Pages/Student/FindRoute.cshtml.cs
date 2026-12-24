using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class FindRouteModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string CurrentLocation { get; set; }

        [BindProperty]
        public string Destination { get; set; }

        [BindProperty]
        public string Shift { get; set; }

        public List<RouteResult> SearchResults { get; set; }
        public List<string> LocationList { get; set; }

        public FindRouteModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            LocationList = await _context.BusStops
                .Select(s => s.StopName)
                .Distinct()
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LocationList = await _context.BusStops
                .Select(s => s.StopName)
                .Distinct()
                .ToListAsync();

            if (string.IsNullOrEmpty(CurrentLocation) || string.IsNullOrEmpty(Destination))
            {
                TempData["ErrorMessage"] = "Please select both current location and destination";
                return Page();
            }

            if (CurrentLocation == Destination)
            {
                TempData["ErrorMessage"] = "Current location and destination cannot be the same";
                return Page();
            }

            var allRoutes = await _context.Routes
                .Include(r => r.Stops)
                .ThenInclude(rs => rs.Stop)
                .Where(r => r.Status == "Active" && (string.IsNullOrEmpty(Shift) || r.Shift == Shift))
                .ToListAsync();

            SearchResults = new List<RouteResult>();

            foreach (var route in allRoutes)
            {
                var orderedStops = route.Stops?
                    .Where(s => s.Stop != null && !string.IsNullOrEmpty(s.Stop.StopName))
                    .OrderBy(s => s.StopOrder)
                    .ToList() ?? new List<RouteStop>();

                var stopNames = orderedStops
                    .Select(s => s.Stop.StopName)
                    .ToList();

                if (stopNames.Contains(CurrentLocation) && stopNames.Contains(Destination))
                {
                    int fromIndex = stopNames.IndexOf(CurrentLocation);
                    int toIndex = stopNames.IndexOf(Destination);
                    int minIndex = System.Math.Min(fromIndex, toIndex);
                    int maxIndex = System.Math.Max(fromIndex, toIndex);
                    int stopsCount = maxIndex - minIndex;

                    string routePath = string.Join(" → ", stopNames);

                    // Sum segment distances strictly between the selected stops using ordered list indices
                    double totalDistance = orderedStops
                        .Skip(minIndex + 1)
                        .Take(stopsCount)
                        .Sum(s => s.DistanceFromPrevious);

                    int etaMinutes = totalDistance > 0 ? (int)System.Math.Round(totalDistance / 30.0 * 60.0) : 5;
                    if (etaMinutes < 1) etaMinutes = 5;

                    SearchResults.Add(new RouteResult
                    {
                        RouteNo = route.RouteNumber,
                        RouteName = route.RouteName,
                        RoutePath = routePath,
                        ETA = $"{etaMinutes}-{etaMinutes + 5} minutes",
                        Stops = stopsCount
                    });
                }
            }

            if (SearchResults.Count == 0)
            {
                TempData["ErrorMessage"] = "No routes found for the selected locations";
            }

            return Page();
        }
    }

    public class RouteResult
    {
        public string RouteNo { get; set; }
        public string RouteName { get; set; }
        public string RoutePath { get; set; }
        public string ETA { get; set; }
        public int Stops { get; set; }
    }
}