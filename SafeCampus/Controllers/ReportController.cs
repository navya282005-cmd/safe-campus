using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Data;
using SafeCampus.Models;

namespace SafeCampus.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _db;

        public ReportController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Report/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Report/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReportIncidentViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = HttpContext.Session.GetInt32("UserId");

            var report = new IncidentReport
            {
                Title = model.Title,
                Description = model.Description,
                IncidentType = model.IncidentType,
                Severity = model.Severity,
                Location = model.Location,
                IncidentDate = model.IncidentDate,
                IsAnonymous = model.IsAnonymous,
                NotifyAuthorities = model.NotifyAuthorities,
                WitnessName = model.WitnessName,
                WitnessContact = model.WitnessContact,
                Status = "Pending",
                ReportedAt = DateTime.UtcNow,
                UserId = model.IsAnonymous ? null : userId
            };

            _db.IncidentReports.Add(report);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Report submitted successfully! Your report ID is #{report.Id}. Our team will review it shortly.";
            return RedirectToAction("MyReports");
        }

        // GET: /Report/MyReports
        public async Task<IActionResult> MyReports()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            List<IncidentReport> reports;

            if (userId == null)
            {
                // Show only anonymous reports note
                reports = new List<IncidentReport>();
                ViewBag.IsGuest = true;
            }
            else
            {
                reports = await _db.IncidentReports
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.ReportedAt)
                    .ToListAsync();
                ViewBag.IsGuest = false;
            }

            return View(reports);
        }

        // GET: /Report/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var report = await _db.IncidentReports
                .Include(r => r.User)
                .Include(r => r.Updates)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (report == null) return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            // Only owner or admin can see details
            if (role != "Admin" && report.UserId != userId)
                return Forbid();

            return View(report);
        }

        // GET: /Report/All (Admin only)
        public async Task<IActionResult> All(string? status, string? type, string? severity)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("Login", "Account");

            var query = _db.IncidentReports.Include(r => r.User).AsQueryable();

            if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
            if (!string.IsNullOrEmpty(type)) query = query.Where(r => r.IncidentType == type);
            if (!string.IsNullOrEmpty(severity)) query = query.Where(r => r.Severity == severity);

            ViewBag.Status = status;
            ViewBag.Type = type;
            ViewBag.Severity = severity;

            return View(await query.OrderByDescending(r => r.ReportedAt).ToListAsync());
        }

        // POST: /Report/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int reportId, string newStatus, string adminNotes)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return Forbid();

            var report = await _db.IncidentReports.FindAsync(reportId);
            if (report == null) return NotFound();

            report.Status = newStatus;
            report.AdminNotes = adminNotes;

            var update = new ReportUpdate
            {
                ReportId = reportId,
                UpdateText = $"Status changed to {newStatus}. {adminNotes}",
                UpdatedBy = HttpContext.Session.GetString("UserName") ?? "Admin",
                UpdatedAt = DateTime.UtcNow
            };

            _db.ReportUpdates.Add(update);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Report status updated successfully.";
            return RedirectToAction("All");
        }
    }
}
