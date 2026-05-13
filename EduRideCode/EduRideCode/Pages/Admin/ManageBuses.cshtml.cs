using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Admin
{
    public class ManageBusesModel : PageModel
    {
        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string BusNumber { get; set; } = "";
        public string DriverName { get; set; } = "";
        public string RouteNumber { get; set; } = "";
        public string TotalRouteTime { get; set; } = "";

        public List<Bus> Buses { get; set; } = new();

        public void OnGet(int? editId, int? deleteId)
        {
            LoadBuses();

            if (deleteId.HasValue)
            {
                Buses.RemoveAll(b => b.Id == deleteId.Value);
                SaveBuses();
                LoadBuses();
            }

            if (editId.HasValue)
            {
                var bus = Buses.FirstOrDefault(b => b.Id == editId.Value);
                if (bus != null)
                {
                    IsEdit = true;
                    EditId = bus.Id;
                    BusNumber = bus.BusNumber;
                    DriverName = bus.DriverName;
                    RouteNumber = bus.RouteNumber;
                    TotalRouteTime = bus.TotalRouteTime;
                }
            }
        }

        public IActionResult OnPost()
        {
            IsEdit = Request.Form["IsEdit"].ToString() == "True";
            EditId = int.Parse(Request.Form["EditId"].ToString() == "" ? "0" : Request.Form["EditId"].ToString());
            BusNumber = Request.Form["BusNumber"].ToString();
            DriverName = Request.Form["DriverName"].ToString();
            RouteNumber = Request.Form["RouteNumber"].ToString();
            TotalRouteTime = Request.Form["TotalRouteTime"].ToString();

            LoadBuses();

            if (IsEdit)
            {
                // Update existing bus
                var bus = Buses.FirstOrDefault(b => b.Id == EditId);
                if (bus != null)
                {
                    bus.BusNumber = BusNumber;
                    bus.DriverName = DriverName;
                    bus.RouteNumber = RouteNumber;
                    bus.TotalRouteTime = TotalRouteTime;
                }
            }
            else
            {
                // Add new bus
                int newId = Buses.Count > 0 ? Buses.Max(b => b.Id) + 1 : 1;
                Buses.Add(new Bus
                {
                    Id = newId,
                    BusNumber = BusNumber,
                    DriverName = DriverName,
                    RouteNumber = RouteNumber,
                    TotalRouteTime = TotalRouteTime
                });
            }

            SaveBuses();
            return RedirectToPage();
        }

        private void LoadBuses()
        {
            Buses = new List<Bus>
            {
                new Bus { Id = 1, BusNumber = "BUS-101", DriverName = "Mr. Ahmed", RouteNumber = "Route A", TotalRouteTime = "45" },
                new Bus { Id = 2, BusNumber = "BUS-102", DriverName = "Mr. Bilal", RouteNumber = "Route B", TotalRouteTime = "50" },
                new Bus { Id = 3, BusNumber = "BUS-103", DriverName = "Mr. Usman", RouteNumber = "Route C", TotalRouteTime = "35" }
            };
        }

        private void SaveBuses()
        {
          
        }
    }

    public class Bus
    {
        public int Id { get; set; }
        public string BusNumber { get; set; } = "";
        public string DriverName { get; set; } = "";
        public string RouteNumber { get; set; } = "";
        public string TotalRouteTime { get; set; } = "";
    }
}