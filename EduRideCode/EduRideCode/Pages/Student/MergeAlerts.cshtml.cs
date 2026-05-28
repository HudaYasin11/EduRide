using EduRideCode.Models;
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

        public List<MergeAlertDisplay> Alerts { get; set; }
        public int UnreadCount { get; set; }

        public MergeAlertsModel(EduRideDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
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
                IsRead = m.IsNotifiedToStudents,
                NewRouteName = m.NewRoute?.RouteName ?? "New Route"
            }).ToList();

            UnreadCount = Alerts.Count(a => !a.IsRead);
        }

        public async Task<IActionResult> OnGetMarkReadAsync(int mergeId)
        {
            var merge = await _context.RouteMergeHistories.FindAsync(mergeId);
            if (merge != null)
            {
                merge.IsNotifiedToStudents = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetMarkAllReadAsync()
        {
            var merges = await _context.RouteMergeHistories
                .Where(m => !m.IsNotifiedToStudents)
                .ToListAsync();

            foreach (var merge in merges)
            {
                merge.IsNotifiedToStudents = true;
            }
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }

    public class MergeAlertDisplay
    {
        public int MergeId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime MergeDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public bool IsRead { get; set; }
        public string NewRouteName { get; set; }
    }
}