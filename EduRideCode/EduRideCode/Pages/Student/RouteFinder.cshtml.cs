using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Student
{
    public class RouteFinderModel : PageModel
    {
        [BindProperty]
        public string CurrentLocation { get; set; }

        [BindProperty]
        public string Destination { get; set; }

        [BindProperty]
        public string Shift { get; set; }

        public List<RouteResult> SearchResults { get; set; }
        public List<string> LocationList { get; set; }

        public void OnGet()
        {
            LocationList = new List<string>
            {
                "Karim Block", "Hostel Gate", "Main Library",
                "Civil Department", "University Gate 1", "Mall Road"
            };
            SearchResults = new List<RouteResult>();
        }

        public IActionResult OnPost()
        {
            LocationList = new List<string>
            {
                "Karim Block", "Hostel Gate", "Main Library",
                "Civil Department", "University Gate 1", "Mall Road"
            };

            if (string.IsNullOrEmpty(CurrentLocation))
            {
                ModelState.AddModelError("", "Current location cannot be empty");
                return Page();
            }

            if (string.IsNullOrEmpty(Destination))
            {
                ModelState.AddModelError("", "Destination cannot be empty");
                return Page();
            }

            if (string.IsNullOrEmpty(Shift))
            {
                ModelState.AddModelError("", "Shift must be selected");
                return Page();
            }

            SearchResults = new List<RouteResult>
            {
                new RouteResult { RouteNo = "R-101", RouteName = "Canal Bank Route", ETA = "25 mins", Stops = 8 },
                new RouteResult { RouteNo = "R-102", RouteName = "Ferozpur Road Route", ETA = "35 mins", Stops = 12 },
                new RouteResult { RouteNo = "R-103", RouteName = "Model Town Route", ETA = "20 mins", Stops = 6 }
            };

            return Page();
        }
    }

    public class RouteResult
    {
        public string RouteNo { get; set; }
        public string RouteName { get; set; }
        public string ETA { get; set; }
        public int Stops { get; set; }
    }
}

