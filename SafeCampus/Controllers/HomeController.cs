using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Data;
using SafeCampus.Models;

namespace SafeCampus.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var recentReports = await _db.IncidentReports
                .Where(r => r.Status != "Dismissed")
                .OrderByDescending(r => r.ReportedAt)
                .Take(5)
                .ToListAsync();

            var tips = await _db.SafetyTips
                .Where(t => t.IsActive)
                .Take(6)
                .ToListAsync();

            var stats = new
            {
                TotalReports = await _db.IncidentReports.CountAsync(),
                Resolved = await _db.IncidentReports.CountAsync(r => r.Status == "Resolved"),
                TotalUsers = await _db.Users.CountAsync(u => u.Role != "Admin"),
                TotalPosts = await _db.ForumPosts.CountAsync(p => p.IsApproved)
            };

            ViewBag.RecentReports = recentReports;
            ViewBag.SafetyTips = tips;
            ViewBag.Stats = stats;
            return View();
        }

        public async Task<IActionResult> Emergency()
        {
            var contacts = await _db.EmergencyContacts
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
            return View(contacts);
        }

        public async Task<IActionResult> SafetyTips()
        {
            var tips = await _db.SafetyTips.Where(t => t.IsActive).ToListAsync();
            return View(tips);
        }

        public IActionResult About() => View();
    }
}
