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

        [BindProperty]
        public string SelectedRoute { get; set; }

        public List<EduRideCode.Models.Route> Routes { get; set; }
        public BusLocationData BusLocation { get; set; }
        public List<StopStatus> StopStatuses { get; set; } = new List<StopStatus>();

        // Map properties
        public string RoutePointsJson { get; set; } = "[]";
        public string StopsJson { get; set; } = "[]";
        public double BusLatitude { get; set; }
        public double BusLongitude { get; set; }
        public double StudentStopLatitude { get; set; }
        public double StudentStopLongitude { get; set; }
        public string StudentStopName { get; set; } = "";

        public TrackETAModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            if (Routes.Any())
            {
                SelectedRoute = Routes.First().RouteName;
                await LoadBusLocation();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .ToListAsync();

            await LoadBusLocation();
            return Page();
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
                    var currentStopObj = stops.FirstOrDefault(s => s.Stop != null && s.Stop.StopName == activeTrip.CurrentStop);
                    currentStopIndex = currentStopObj != null ? currentStopObj.StopOrder - 1 : -1;
                }

                // Calculate progress
                double progress = stops.Count > 0 && currentStopIndex >= 0
                    ? (double)(currentStopIndex + 1) / stops.Count * 100
                    : 0;

                // Calculate ETA based on remaining distance
                double remainingDistance = stops
                    .Where(s => s.StopOrder > currentStopIndex + 1)
                    .Sum(s => s.DistanceFromPrevious);

                int etaMinutes = remainingDistance > 0 ? (int)(remainingDistance / 30 * 60) : 2;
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

                    // Generate coordinates for map (simulated - in real app use actual lat/lng from BusStop)
                    if (stop.Stop != null)
                    {
                        // Simulate coordinates based on stop order
                        double lat = 31.5204 + (i * 0.003);
                        double lng = 74.3587 + (i * 0.002);

                        routePointsList.Add($"[{lat},{lng}]");
                        stopsList.Add(new { name = stop.Stop.StopName, lat = lat, lng = lng });
                    }
                }

                // Set map data
                RoutePointsJson = $"[{string.Join(",", routePointsList)}]";
                StopsJson = JsonSerializer.Serialize(stopsList);

                // Set bus location (simulated - use actual trip location if available)
                BusLatitude = 31.5204 + (currentStopIndex + 1) * 0.003;
                BusLongitude = 74.3587 + (currentStopIndex + 1) * 0.002;

                // Set student stop location (first stop or student's assigned stop)
                if (stops.Any() && stops.First().Stop != null)
                {
                    StudentStopLatitude = 31.5210;
                    StudentStopLongitude = 74.3590;
                    StudentStopName = stops.First().Stop.StopName ?? "Your Stop";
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