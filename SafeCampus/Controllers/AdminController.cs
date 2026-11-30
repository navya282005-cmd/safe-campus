using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Data;
using SafeCampus.Models;

namespace SafeCampus.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var vm = new DashboardViewModel
            {
                TotalReports = await _db.IncidentReports.CountAsync(),
                PendingReports = await _db.IncidentReports.CountAsync(r => r.Status == "Pending"),
                ResolvedReports = await _db.IncidentReports.CountAsync(r => r.Status == "Resolved"),
                TotalUsers = await _db.Users.CountAsync(u => u.Role != "Admin"),
                TotalPosts = await _db.ForumPosts.CountAsync(p => p.IsApproved),
                RecentReports = await _db.IncidentReports
                    .Include(r => r.User)
                    .OrderByDescending(r => r.ReportedAt)
                    .Take(10)
                    .ToListAsync(),
                RecentPosts = await _db.ForumPosts
                    .Include(p => p.User)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(5)
                    .ToListAsync(),
                ReportsByType = await _db.IncidentReports
                    .GroupBy(r => r.IncidentType)
                    .ToDictionaryAsync(g => g.Key, g => g.Count()),
                ReportsBySeverity = await _db.IncidentReports
                    .GroupBy(r => r.Severity)
                    .ToDictionaryAsync(g => g.Key, g => g.Count())
            };

            return View(vm);
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var users = await _db.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
            return View(users);
        }

        // POST: /Admin/ToggleUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUser(int userId)
        {
            if (!IsAdmin()) return Forbid();

            var user = await _db.Users.FindAsync(userId);
            if (user != null && user.Role != "Admin")
            {
                user.IsActive = !user.IsActive;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"User {user.FullName} has been {(user.IsActive ? "activated" : "deactivated")}.";
            }
            return RedirectToAction("Users");
        }

        // POST: /Admin/VerifyUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyUser(int userId)
        {
            if (!IsAdmin()) return Forbid();

            var user = await _db.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsVerified = true;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"User {user.FullName} has been verified.";
            }
            return RedirectToAction("Users");
        }

        // GET: /Admin/EmergencyContacts
        public async Task<IActionResult> EmergencyContacts()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var contacts = await _db.EmergencyContacts.OrderBy(c => c.SortOrder).ToListAsync();
            return View(contacts);
        }

        // POST: /Admin/AddContact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddContact(EmergencyContact contact)
        {
            if (!IsAdmin()) return Forbid();
            _db.EmergencyContacts.Add(contact);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Emergency contact added.";
            return RedirectToAction("EmergencyContacts");
        }

        // POST: /Admin/DeleteContact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContact(int id)
        {
            if (!IsAdmin()) return Forbid();
            var contact = await _db.EmergencyContacts.FindAsync(id);
            if (contact != null) { _db.EmergencyContacts.Remove(contact); await _db.SaveChangesAsync(); }
            TempData["Success"] = "Contact deleted.";
            return RedirectToAction("EmergencyContacts");
        }
    }
}
