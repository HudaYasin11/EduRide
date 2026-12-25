using EduRideCode.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class BusSchedulesModel : PageModel
    {
        private readonly EduRideDbContext _context;

        [BindProperty]
        public string SelectedRoute { get; set; } = "";

        [BindProperty]
        public string SelectedDay { get; set; } = "";

        [BindProperty]
        public string SelectedShift { get; set; } = "";

        public List<ScheduleDisplay> Schedules { get; set; } = new();
        public List<string> Routes { get; set; } = new();
        public List<string> Days { get; set; } = new();
        public List<string> Shifts { get; set; } = new();
        public string UserInitials { get; set; } = "ST";

        public BusSchedulesModel(EduRideDbContext context)
        {
            _context = context;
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

            if (!string.IsNullOrEmpty(route))
            {
                SelectedRoute = route;
            }

            await LoadFilters();
            await LoadSchedules();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();
            await LoadFilters();
            await LoadSchedules();
            return Page();
        }

        public async Task<IActionResult> OnGetDownloadPdfAsync(string? route, string? day, string? shift)
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToPage("/Account/Login");
            }

            SelectedRoute = route ?? "";
            SelectedDay = day ?? "";
            SelectedShift = shift ?? "";
            await LoadSchedules();

            using var stream = new MemoryStream();
            var doc = new Document(PageSize.A4, 36, 36, 36, 36);
            PdfWriter.GetInstance(doc, stream);
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

            doc.Add(new Paragraph("EduRide - Bus Schedules", titleFont));
            doc.Add(new Paragraph($"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}", normalFont));
            doc.Add(new Paragraph(" "));

            var table = new PdfPTable(6) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 24f, 22f, 14f, 14f, 12f, 14f });

            foreach (var h in new[] { "Route", "Stop", "Arrival", "Departure", "Shift", "Day" })
            {
                table.AddCell(new PdfPCell(new Phrase(h, boldFont))
                {
                    BackgroundColor = new BaseColor(230, 235, 245),
                    Padding = 6
                });
            }

            foreach (var s in Schedules)
            {
                table.AddCell(new PdfPCell(new Phrase(s.RouteName, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(s.StopName, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(s.ArrivalTime, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(s.DepartureTime, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(s.Shift, normalFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(s.DayOfWeek, normalFont)) { Padding = 5 });
            }

            doc.Add(table);
            doc.Close();

            return File(stream.ToArray(), "application/pdf", $"EduRide_Schedules_{DateTime.Now:yyyyMMdd}.pdf");
        }

        private async Task LoadFilters()
        {
            Routes = await _context.Routes
                .Where(r => r.Status == "Active")
                .Select(r => r.RouteName)
                .ToListAsync();

            Days = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            Shifts = new List<string> { "Morning", "Evening" };
        }

        private async Task LoadSchedules()
        {
            var query = _context.BusSchedules
                .Include(s => s.Route)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SelectedRoute))
            {
                query = query.Where(s => s.Route != null && s.Route.RouteName == SelectedRoute);
            }

            if (!string.IsNullOrEmpty(SelectedDay))
            {
                query = query.Where(s => s.DayOfWeek == SelectedDay);
            }

            if (!string.IsNullOrEmpty(SelectedShift))
            {
                query = query.Where(s => s.Shift == SelectedShift);
            }

            var schedules = await query.ToListAsync();

            Schedules = schedules.Select(s => new ScheduleDisplay
            {
                RouteName = s.Route?.RouteName ?? "Unknown",
                StopName = s.StopName,
                ArrivalTime = s.ArrivalTime.ToString(@"hh\:mm"),
                DepartureTime = s.DepartureTime.ToString(@"hh\:mm"),
                Shift = s.Shift,
                DayOfWeek = s.DayOfWeek
            }).ToList();
        }
    }

    public class ScheduleDisplay
    {
        public string RouteName { get; set; }
        public string StopName { get; set; }
        public string ArrivalTime { get; set; }
        public string DepartureTime { get; set; }
        public string Shift { get; set; }
        public string DayOfWeek { get; set; }
    }
}