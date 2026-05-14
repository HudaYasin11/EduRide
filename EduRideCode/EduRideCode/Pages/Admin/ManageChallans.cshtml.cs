using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EduRideCode.Pages.Admin
{
    public class ManageChallansModel : PageModel
    {
        public List<Challan> Challans { get; set; } = new();

        public void OnGet(int? markPaid, int? deleteId)
        {
            LoadChallans();

            // Handle Delete
            if (deleteId.HasValue)
            {
                Challans.RemoveAll(c => c.Id == deleteId.Value);
                SaveChallans();
                LoadChallans();
            }

            if (markPaid.HasValue)
            {
                var challan = Challans.FirstOrDefault(c => c.Id == markPaid.Value);
                if (challan != null)
                {
                    challan.Status = "Paid";
                    SaveChallans();
                    LoadChallans();
                }
            }
        }

        public IActionResult OnPost()
        {
            string offenderType = Request.Form["OffenderType"].ToString();
            string offenderId = Request.Form["OffenderId"].ToString();
            string busNumber = Request.Form["BusNumber"].ToString();
            decimal amount = decimal.Parse(Request.Form["Amount"].ToString());
            string violationType = Request.Form["ViolationType"].ToString();
            string description = Request.Form["Description"].ToString();

            LoadChallans();

            int newId = Challans.Count > 0 ? Challans.Max(c => c.Id) + 1 : 1;
            Challans.Add(new Challan
            {
                Id = newId,
                OffenderType = offenderType,
                OffenderId = offenderId,
                BusNumber = busNumber,
                Amount = amount,
                ViolationType = violationType,
                Description = description,
                Status = "Unpaid",
                IssueDate = DateTime.Now.ToString("yyyy-MM-dd")
            });

            SaveChallans();
            return RedirectToPage();
        }

        private void LoadChallans()
        {
            Challans = new List<Challan>
            {
                new Challan { Id = 1, OffenderType = "student", OffenderId = "2020CS-01", BusNumber = "BUS-101", Amount = 500, ViolationType = "Misbehavior", Description = "Rude behavior with driver", Status = "Unpaid", IssueDate = "2026-05-10" },
                new Challan { Id = 2, OffenderType = "student", OffenderId = "2020CS-15", BusNumber = "BUS-102", Amount = 300, ViolationType = "Littering", Description = "Littered inside bus", Status = "Paid", IssueDate = "2026-05-08" },
                new Challan { Id = 3, OffenderType = "driver", OffenderId = "DRV-001", BusNumber = "BUS-103", Amount = 1000, ViolationType = "Speeding", Description = "Exceeded speed limit", Status = "Unpaid", IssueDate = "2026-05-05" }
            };
        }

        private void SaveChallans()
        {
        }
    }

    public class Challan
    {
        public int Id { get; set; }
        public string OffenderType { get; set; } = "";
        public string OffenderId { get; set; } = "";
        public string BusNumber { get; set; } = "";
        public decimal Amount { get; set; }
        public string ViolationType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
        public string IssueDate { get; set; } = "";
    }
}