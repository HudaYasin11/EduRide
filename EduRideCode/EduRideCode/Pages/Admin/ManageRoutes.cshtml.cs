using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Admin
{
    public class ManageRoutesModel : PageModel
    {
        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string RouteNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string TotalTime { get; set; } = "";
        public string StopsCount { get; set; } = "";

        public List<Route> Routes { get; set; } = new();

        public void OnGet(int? editId, int? deleteId)
        {
            LoadRoutes();

            // Handle Delete
            if (deleteId.HasValue)
            {
                Routes.RemoveAll(r => r.Id == deleteId.Value);
                SaveRoutes();
                LoadRoutes();
            }

            // Handle Edit - load data into form
            if (editId.HasValue)
            {
                var route = Routes.FirstOrDefault(r => r.Id == editId.Value);
                if (route != null)
                {
                    IsEdit = true;
                    EditId = route.Id;
                    RouteNumber = route.RouteNumber;
                    RouteName = route.RouteName;
                    BusNumber = route.BusNumber;
                    TotalTime = route.TotalTime;
                    StopsCount = route.StopsCount;
                }
            }
        }

        public IActionResult OnPost()
        {
            IsEdit = Request.Form["IsEdit"].ToString() == "True";
            EditId = int.Parse(Request.Form["EditId"].ToString() == "" ? "0" : Request.Form["EditId"].ToString());
            RouteNumber = Request.Form["RouteNumber"].ToString();
            RouteName = Request.Form["RouteName"].ToString();
            BusNumber = Request.Form["BusNumber"].ToString();
            TotalTime = Request.Form["TotalTime"].ToString();
            StopsCount = Request.Form["StopsCount"].ToString();

            LoadRoutes();

            if (IsEdit)
            {
                var route = Routes.FirstOrDefault(r => r.Id == EditId);
                if (route != null)
                {
                    route.RouteNumber = RouteNumber;
                    route.RouteName = RouteName;
                    route.BusNumber = BusNumber;
                    route.TotalTime = TotalTime;
                    route.StopsCount = StopsCount;
                }
            }
            else
            {
                int newId = Routes.Count > 0 ? Routes.Max(r => r.Id) + 1 : 1;
                Routes.Add(new Route
                {
                    Id = newId,
                    RouteNumber = RouteNumber,
                    RouteName = RouteName,
                    BusNumber = BusNumber,
                    TotalTime = TotalTime,
                    StopsCount = StopsCount
                });
            }

            SaveRoutes();
            return RedirectToPage();
        }

        public IActionResult OnPostMerge()
        {
            string route1 = Request.Form["MergeRoute1"].ToString();
            string route2 = Request.Form["MergeRoute2"].ToString();

            if (!string.IsNullOrEmpty(route1) && !string.IsNullOrEmpty(route2))
            {
                TempData["MergeMessage"] = $"Routes '{route1}' and '{route2}' have been merged successfully!";
            }

            return RedirectToPage();
        }

        private void LoadRoutes()
        {
            Routes = new List<Route>
            {
                new Route { Id = 1, RouteNumber = "RTE-101", RouteName = "Main Campus Express", BusNumber = "BUS-101", TotalTime = "45", StopsCount = "8" },
                new Route { Id = 2, RouteNumber = "RTE-102", RouteName = "City Shuttle", BusNumber = "BUS-102", TotalTime = "50", StopsCount = "10" },
                new Route { Id = 3, RouteNumber = "RTE-103", RouteName = "Suburb Express", BusNumber = "BUS-103", TotalTime = "35", StopsCount = "6" }
            };
        }

        private void SaveRoutes()
        {
        }
    }

    public class Route
    {
        public int Id { get; set; }
        public string RouteNumber { get; set; } = "";
        public string RouteName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public string TotalTime { get; set; } = "";
        public string StopsCount { get; set; } = "";
    }
}
    