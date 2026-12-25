using EduRideCode.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduRideCode.Pages.Student
{
    public class MergeAlertsModel : PageModel
    {
        private readonly EduRideDbContext _context;

        public List<MergeAlertDisplay> Alerts { get; set; } = new();
        public int UnreadCount { get; set; }
        public string UserInitials { get; set; } = "ST";

        public MergeAlertsModel(EduRideDbContext context)
        {
            _context = context;
        }

        private string GetStudentInitials()
        {
            var name = HttpContext.Session.GetString("StudentName") ?? "";
            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : "ST";
        }

        private string GetCookieName(int studentId) => $"eduride_read_merges_{studentId}";

        private HashSet<int> GetReadMergeIds(int studentId)
        {
            var cookie = Request.Cookies[GetCookieName(studentId)];
            if (string.IsNullOrWhiteSpace(cookie)) return new HashSet<int>();

            var ids = new HashSet<int>();
            foreach (var part in cookie.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(part, out int id)) ids.Add(id);
            }
            return ids;
        }

        private void SaveReadMergeIds(int studentId, HashSet<int> ids)
        {
            Response.Cookies.Append(GetCookieName(studentId), string.Join(",", ids), new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            UserInitials = GetStudentInitials();
            var readIds = GetReadMergeIds(studentId.Value);

            var merges = await _context.RouteMergeHistories
                .Include(m => m.OriginalRoute1)
                .Include(m => m.OriginalRoute2)
                .Include(m => m.NewRoute)
                .Where(m => m.MergeDate >= DateTime.Now.AddDays(-30))
                .OrderByDescending(m => m.MergeDate)
                .ToListAsync();

            Alerts = merges.Select(m => new MergeAlertDisplay
            {
                MergeId = m.MergeId,
                Title = $"Route {m.OriginalRoute1?.RouteName} and {m.OriginalRoute2?.RouteName} have been merged",
                Message = $"Effective from {m.EffectiveDate:dd-MMM-yyyy}, these routes will operate as a single route called '{m.NewRoute?.RouteName}'.",
                MergeDate = m.MergeDate,
                EffectiveDate = m.EffectiveDate,
                IsRead = readIds.Contains(m.MergeId),
                NewRouteName = m.NewRoute?.RouteName ?? "New Route"
            }).ToList();

            UnreadCount = Alerts.Count(a => !a.IsRead);
            return Page();
        }

        public IActionResult OnPostMarkRead(int mergeId)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var readIds = GetReadMergeIds(studentId.Value);
            readIds.Add(mergeId);
            SaveReadMergeIds(studentId.Value, readIds);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostMarkAllReadAsync()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");
            if (studentId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            var readIds = GetReadMergeIds(studentId.Value);
            var recentIds = await _context.RouteMergeHistories
                .Where(m => m.MergeDate >= DateTime.Now.AddDays(-30))
                .Select(m => m.MergeId)
                .ToListAsync();

            foreach (var id in recentIds) readIds.Add(id);
            SaveReadMergeIds(studentId.Value, readIds);
            return RedirectToPage();
        }
    }

    public class MergeAlertDisplay
    {
        public int MergeId { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime MergeDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsRead { get; set; }
        public string NewRouteName { get; set; } = "";
    }
}