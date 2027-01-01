using EduRideCode.BL;
using EduRideCode.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class TrackETAModel : PageModel
    {
        private readonly EduRideDbContext _context;
        private readonly ETACalculator _etaCalculator;

        [BindProperty]
        public string SelectedRoute { get; set; } = "";

        public List<EduRideCode.Models.Route> Routes { get; set; } = new();
        public BusLocationData? BusLocation { get; set; }
        public List<StopStatus> StopStatuses { get; set; } = new List<StopStatus>();
        public string UserInitials { get; set; } = "ST";

        // Map properties
        public string RoutePointsJson { get; set; } = "[]";
        public string StopsJson { get; set; } = "[]";
        public double BusLatitude { get; set; } = 31.5204;
        public double BusLongitude { get; set; } = 74.3587;
        public double StudentStopLatitude { get; set; } = 31.5210;
        public double StudentStopLongitude { get; set; } = 74.3590;
        public string StudentStopName { get; set; } = "";

        public TrackETAModel(EduRideDbContext context, ETACalculator etaCalculator)
        {
            _context = context;
            _etaCalculator = etaCalculator;
        }

        private string GetStudentInitials()
        {
            var name = HttpContext.Session.GetString("StudentName") ?? "";
            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "ST";
        }

        public async Task<IActionResult> OnGetAsync(string? route)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();

            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            if (!string.IsNullOrEmpty(route) && Routes.Any(r => r.RouteName == route))
            {
                SelectedRoute = route;
                await LoadBusLocation();
            }
            else if (Routes.Any())
            {
                SelectedRoute = Routes.First().RouteName;
                await LoadBusLocation();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();

            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            await LoadBusLocation();
            return Page();
        }

        public async Task<IActionResult> OnGetLiveAsync(string route)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return Unauthorized();
            }

            SelectedRoute = route ?? "";
            await LoadBusLocation();

            if (BusLocation == null)
            {
                return new JsonResult(new { found = false });
            }

            return new JsonResult(new
            {
                found = true,
                busNumber = BusLocation.BusNumber,
                currentLocation = BusLocation.CurrentLocation,
                nextStop = BusLocation.NextStop,
                eta = BusLocation.ETA,
                progress = BusLocation.Progress,
                status = BusLocation.Status,
                lat = BusLatitude,
                lng = BusLongitude
            });
        }

        private async Task LoadBusLocation()
        {
            var route = await _context.Routes
                .Include(r => r.Stops)
                .ThenInclude(rs => rs.Stop)
                .FirstOrDefaultAsync(r => r.RouteName == SelectedRoute);

            if (route == null) return;

            // Find active bus on this route
            var bus = await _context.Buses
                .FirstOrDefaultAsync(b => b.RouteId == route.RouteId && b.Status == "Active");

            if (bus != null)
            {
                var activeTrip = await _context.Trips
                    .FirstOrDefaultAsync(t => t.BusId == bus.BusId && t.Status == "Active");

                var stops = route.Stops?.OrderBy(s => s.StopOrder).ToList() ?? new List<RouteStop>();
                int currentStopIndex = -1;

                if (activeTrip != null && !string.IsNullOrEmpty(activeTrip.CurrentStop))
                {
                    currentStopIndex = stops.FindIndex(s => s.Stop != null && s.Stop.StopName == activeTrip.CurrentStop);
                }

                // Calculate progress
                double progress = stops.Count > 0 && currentStopIndex >= 0
                    ? (double)(currentStopIndex + 1) / stops.Count * 100
                    : 0;

                // Calculate ETA based on remaining segment distances via ETACalculator
                double remainingDistance = currentStopIndex >= 0
                    ? stops.Skip(currentStopIndex + 1).Sum(s => s.DistanceFromPrevious)
                    : stops.Sum(s => s.DistanceFromPrevious);

                int speedKmh = (activeTrip != null && activeTrip.Speed > 0)
                    ? activeTrip.Speed
                    : _etaCalculator.GetAverageSpeedForRoute(route.RouteId);

                int etaMinutes = remainingDistance > 0
                    ? _etaCalculator.CalculateETA((int)Math.Ceiling(remainingDistance), speedKmh)
                    : 2;
                if (etaMinutes < 1) etaMinutes = 2;

                BusLocation = new BusLocationData
                {
                    RouteName = route.RouteName,
                    CurrentLocation = activeTrip?.CurrentStop ?? "On route",
                    NextStop = activeTrip?.NextStop ?? "Final destination",
                    ETA = etaMinutes,
                    Progress = (int)progress,
                    BusNumber = bus.BusNumber,
                    Status = activeTrip?.Status ?? "Active"
                };

                // Build stop statuses for display
                StopStatuses = new List<StopStatus>();
                var routePointsList = new List<string>();
                var stopsList = new List<object>();

                for (int i = 0; i < stops.Count; i++)
                {
                    var stop = stops[i];
                    string status = "pending";
                    if (i < currentStopIndex) status = "completed";
                    else if (i == currentStopIndex) status = "current";

                    StopStatuses.Add(new StopStatus
                    {
                        StopName = stop.Stop?.StopName ?? $"Stop {i + 1}",
                        Status = status
                    });

                    // Use real coordinates from BusStop when present, falling back to simulated coordinates
                    if (stop.Stop != null)
                    {
                        double lat = stop.Stop.Latitude != 0 ? stop.Stop.Latitude : 31.5204 + (i * 0.003);
                        double lng = stop.Stop.Longitude != 0 ? stop.Stop.Longitude : 74.3587 + (i * 0.002);

                        routePointsList.Add($"[{lat},{lng}]");
                        stopsList.Add(new { name = stop.Stop.StopName, lat = lat, lng = lng });
                    }
                }

                // Set map data
                RoutePointsJson = $"[{string.Join(",", routePointsList)}]";
                StopsJson = JsonSerializer.Serialize(stopsList);

                // Use real active trip coordinates when present
                if (activeTrip != null && activeTrip.CurrentLatitude != 0 && activeTrip.CurrentLongitude != 0)
                {
                    BusLatitude = activeTrip.CurrentLatitude;
                    BusLongitude = activeTrip.CurrentLongitude;
                }
                else
                {
                    BusLatitude = 31.5204 + (currentStopIndex + 1) * 0.003;
                    BusLongitude = 74.3587 + (currentStopIndex + 1) * 0.002;
                }

                // Set student stop location (first stop on route)
                if (stops.Any() && stops.First().Stop != null)
                {
                    var firstStop = stops.First().Stop;
                    StudentStopLatitude = firstStop.Latitude != 0 ? firstStop.Latitude : 31.5210;
                    StudentStopLongitude = firstStop.Longitude != 0 ? firstStop.Longitude : 74.3590;
                    StudentStopName = firstStop.StopName ?? "Your Stop";
                }
            }
            else
            {
                BusLocation = new BusLocationData
                {
                    RouteName = route.RouteName,
                    CurrentLocation = "No active bus on this route",
                    NextStop = "N/A",
                    ETA = 0,
                    Progress = 0,
                    Status = "Inactive"
                };
                StopStatuses = new List<StopStatus>();

                // Set default map data
                RoutePointsJson = "[]";
                StopsJson = "[]";
                BusLatitude = 31.5204;
                BusLongitude = 74.3587;
                StudentStopLatitude = 31.5210;
                StudentStopLongitude = 74.3590;
                StudentStopName = "University Main Gate";
            }
        }
    }

    public class BusLocationData
    {
        public string RouteName { get; set; } = "";
        public string CurrentLocation { get; set; } = "Unknown";
        public string NextStop { get; set; } = "N/A";
        public int ETA { get; set; }
        public int Progress { get; set; }
        public string BusNumber { get; set; } = "";
        public string Status { get; set; } = "Unknown";
    }

    public class StopStatus
    {
        public string StopName { get; set; } = "Unknown";
        public string Status { get; set; } = "Unknown";
    }
}