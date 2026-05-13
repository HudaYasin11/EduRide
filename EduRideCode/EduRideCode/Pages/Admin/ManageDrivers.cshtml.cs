using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EduRideCode.Pages.Admin
{
    public class ManageDriversModel : PageModel
    {
        public bool IsEdit { get; set; }
        public int EditId { get; set; }
        public string DriverName { get; set; } = "";
        public int DriverAge { get; set; }
        public string LicenseNumber { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string DriverAddress { get; set; } = "";
        public string AssignedBus { get; set; } = "";
        public int Experience { get; set; }
        public decimal Salary { get; set; }
        public string Status { get; set; } = "Active";

        public List<Driver> Drivers { get; set; } = new();

        public void OnGet(int? editId, int? deleteId)
        {
            LoadDrivers();

            if (deleteId.HasValue)
            {
                Drivers.RemoveAll(d => d.Id == deleteId.Value);
                SaveDrivers();
                LoadDrivers();
            }

            if (editId.HasValue)
            {
                var driver = Drivers.FirstOrDefault(d => d.Id == editId.Value);
                if (driver != null)
                {
                    IsEdit = true;
                    EditId = driver.Id;
                    DriverName = driver.Name;
                    DriverAge = driver.Age;
                    LicenseNumber = driver.LicenseNumber;
                    PhoneNumber = driver.PhoneNumber;
                    DriverAddress = driver.Address;
                    AssignedBus = driver.AssignedBus;
                    Experience = driver.Experience;
                    Salary = driver.Salary;
                    Status = driver.Status;
                }
            }
        }

        public IActionResult OnPost()
        {
            IsEdit = Request.Form["IsEdit"].ToString() == "True";
            EditId = int.Parse(Request.Form["EditId"].ToString() == "" ? "0" : Request.Form["EditId"].ToString());
            DriverName = Request.Form["DriverName"].ToString();
            DriverAge = int.Parse(Request.Form["DriverAge"].ToString());
            LicenseNumber = Request.Form["LicenseNumber"].ToString();
            PhoneNumber = Request.Form["PhoneNumber"].ToString();
            DriverAddress = Request.Form["DriverAddress"].ToString();
            AssignedBus = Request.Form["AssignedBus"].ToString();
            Experience = int.Parse(Request.Form["Experience"].ToString());
            Salary = decimal.Parse(Request.Form["Salary"].ToString());
            Status = Request.Form["Status"].ToString();

            LoadDrivers();

            if (IsEdit)
            {
                var driver = Drivers.FirstOrDefault(d => d.Id == EditId);
                if (driver != null)
                {
                    driver.Name = DriverName;
                    driver.Age = DriverAge;
                    driver.LicenseNumber = LicenseNumber;
                    driver.PhoneNumber = PhoneNumber;
                    driver.Address = DriverAddress;
                    driver.AssignedBus = AssignedBus;
                    driver.Experience = Experience;
                    driver.Salary = Salary;
                    driver.Status = Status;
                }
            }
            else
            {
                int newId = Drivers.Count > 0 ? Drivers.Max(d => d.Id) + 1 : 1;
                Drivers.Add(new Driver
                {
                    Id = newId,
                    Name = DriverName,
                    Age = DriverAge,
                    LicenseNumber = LicenseNumber,
                    PhoneNumber = PhoneNumber,
                    Address = DriverAddress,
                    AssignedBus = AssignedBus,
                    Experience = Experience,
                    Salary = Salary,
                    Status = Status
                });
            }

            SaveDrivers();
            return RedirectToPage();
        }

        private void LoadDrivers()
        {
            Drivers = new List<Driver>
            {
                new Driver { Id = 1, Name = "Mr. Ahmed Ali", Age = 35, LicenseNumber = "LHR-12345", PhoneNumber = "0300-1234567", Address = "Lahore", AssignedBus = "BUS-101", Experience = 8, Salary = 45000, Status = "Active" },
                new Driver { Id = 2, Name = "Mr. Bilal Hassan", Age = 42, LicenseNumber = "LHR-67890", PhoneNumber = "0300-2345678", Address = "Lahore", AssignedBus = "BUS-102", Experience = 15, Salary = 55000, Status = "Active" },
                new Driver { Id = 3, Name = "Mr. Usman Khan", Age = 28, LicenseNumber = "LHR-11111", PhoneNumber = "0300-3456789", Address = "Lahore", AssignedBus = "BUS-103", Experience = 3, Salary = 35000, Status = "Active" }
            };
        }

        private void SaveDrivers()
        {
        }
    }

    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string LicenseNumber { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Address { get; set; } = "";
        public string AssignedBus { get; set; } = "";
        public int Experience { get; set; }
        public decimal Salary { get; set; }
        public string Status { get; set; } = "";
    }
}