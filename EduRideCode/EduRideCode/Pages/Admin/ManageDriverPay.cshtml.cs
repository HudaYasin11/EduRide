using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduRideCode.Pages.Admin
{
    public class ManagePayModel : PageModel
    {
        public List<DriverInfo> Drivers { get; set; } = new();
        public List<SalaryRecord> Salaries { get; set; } = new();

        public int TotalDrivers { get; set; }
        public decimal TotalPayroll { get; set; }
        public int PaidDrivers { get; set; }
        public int PendingDrivers { get; set; }
        public string SelectedMonth { get; set; } = "";
        public string SelectedMonthName { get; set; } = "";

        public void OnGet(string month, int? markPaid, int? deleteId)
        {
            // Set selected month
            SelectedMonth = string.IsNullOrEmpty(month) ? DateTime.Now.ToString("yyyy-MM") : month;
            SelectedMonthName = GetMonthName(SelectedMonth);

            LoadDrivers();
            LoadSalaries();

            // Handle Mark as Paid
            if (markPaid.HasValue)
            {
                var salary = Salaries.FirstOrDefault(s => s.Id == markPaid.Value);
                if (salary != null)
                {
                    salary.Status = "Paid";
                    salary.PaymentDate = DateTime.Now.ToString("yyyy-MM-dd");
                    SaveSalaries();
                    LoadSalaries();
                }
            }

            // Handle Delete
            if (deleteId.HasValue)
            {
                Salaries.RemoveAll(s => s.Id == deleteId.Value);
                SaveSalaries();
                LoadSalaries();
            }

            CalculateStats();
        }

        public IActionResult OnPost()
        {
            LoadDrivers();
            LoadSalaries();

            // Get form values
            int driverId = int.Parse(Request.Form["DriverId"].ToString());
            decimal baseSalary = decimal.Parse(Request.Form["BaseSalary"].ToString());
            decimal bonus = string.IsNullOrEmpty(Request.Form["Bonus"].ToString()) ? 0 : decimal.Parse(Request.Form["Bonus"].ToString());
            decimal deductions = string.IsNullOrEmpty(Request.Form["Deductions"].ToString()) ? 0 : decimal.Parse(Request.Form["Deductions"].ToString());
            int attendanceDays = int.Parse(Request.Form["AttendanceDays"].ToString());
            string status = Request.Form["Status"].ToString();

            // Find driver
            var driver = Drivers.FirstOrDefault(d => d.Id == driverId);
            if (driver != null)
            {
                decimal netSalary = baseSalary + bonus - deductions;

                int newId = Salaries.Count > 0 ? Salaries.Max(s => s.Id) + 1 : 1;
                Salaries.Add(new SalaryRecord
                {
                    Id = newId,
                    DriverId = driverId,
                    DriverName = driver.Name,
                    BusNumber = driver.AssignedBus,
                    BaseSalary = baseSalary,
                    Bonus = bonus,
                    Deductions = deductions,
                    NetSalary = netSalary,
                    AttendanceDays = attendanceDays,
                    Status = status,
                    PaymentDate = status == "Paid" ? DateTime.Now.ToString("yyyy-MM-dd") : "-",
                    Month = SelectedMonth
                });

                SaveSalaries();
            }

            return RedirectToPage(new { month = SelectedMonth });
        }

        private void LoadDrivers()
        {
            Drivers = new List<DriverInfo>
            {
                new DriverInfo { Id = 1, Name = "Mr. Ahmed Ali", AssignedBus = "BUS-101" },
                new DriverInfo { Id = 2, Name = "Mr. Bilal Hassan", AssignedBus = "BUS-102" },
                new DriverInfo { Id = 3, Name = "Mr. Usman Khan", AssignedBus = "BUS-103" }
            };
        }

        private void LoadSalaries()
        {
            Salaries = new List<SalaryRecord>
            {
                new SalaryRecord { Id = 1, DriverId = 1, DriverName = "Mr. Ahmed Ali", BusNumber = "BUS-101", BaseSalary = 45000, Bonus = 2000, Deductions = 500, NetSalary = 46500, AttendanceDays = 25, Status = "Paid", PaymentDate = "2026-05-01", Month = "2026-05" },
                new SalaryRecord { Id = 2, DriverId = 2, DriverName = "Mr. Bilal Hassan", BusNumber = "BUS-102", BaseSalary = 55000, Bonus = 3000, Deductions = 1000, NetSalary = 57000, AttendanceDays = 26, Status = "Pending", PaymentDate = "-", Month = "2026-05" },
                new SalaryRecord { Id = 3, DriverId = 3, DriverName = "Mr. Usman Khan", BusNumber = "BUS-103", BaseSalary = 35000, Bonus = 1000, Deductions = 0, NetSalary = 36000, AttendanceDays = 24, Status = "Pending", PaymentDate = "-", Month = "2026-05" }
            };

            Salaries = Salaries.Where(s => s.Month == SelectedMonth).ToList();
        }

        private void SaveSalaries()
        {
        }

        private void CalculateStats()
        {
            TotalDrivers = Drivers.Count;
            TotalPayroll = Salaries.Sum(s => s.NetSalary);
            PaidDrivers = Salaries.Count(s => s.Status == "Paid");
            PendingDrivers = Salaries.Count(s => s.Status == "Pending");
        }

        private string GetMonthName(string month)
        {
            return month switch
            {
                "2026-01" => "January 2026",
                "2026-02" => "February 2026",
                "2026-03" => "March 2026",
                "2026-04" => "April 2026",
                "2026-05" => "May 2026",
                "2026-06" => "June 2026",
                _ => DateTime.Now.ToString("MMMM yyyy")
            };
        }
    }

    public class DriverInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string AssignedBus { get; set; } = "";
    }

    public class SalaryRecord
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public string DriverName { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetSalary { get; set; }
        public int AttendanceDays { get; set; }
        public string Status { get; set; } = "";
        public string PaymentDate { get; set; } = "";
        public string Month { get; set; } = "";
    }
}