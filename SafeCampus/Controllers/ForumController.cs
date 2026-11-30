using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafeCampus.Data;
using SafeCampus.Models;

namespace SafeCampus.Controllers
{
    public class ForumController : Controller
    {
        private readonly AppDbContext _db;

        public ForumController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Forum
        public async Task<IActionResult> Index(string? category)
        {
            var query = _db.ForumPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .Where(p => p.IsApproved)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            ViewBag.Category = category;
            return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        // GET: /Forum/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var post = await _db.ForumPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsApproved);

            if (post == null) return NotFound();
            return View(post);
        }

        // GET: /Forum/Create
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: /Forum/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ForumPost model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(model);

            model.UserId = userId.Value;
            model.CreatedAt = DateTime.UtcNow;
            model.IsApproved = true;

            _db.ForumPosts.Add(model);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Your post has been published!";
            return RedirectToAction("Index");
        }

        // POST: /Forum/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, string content, bool isAnonymous)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var comment = new ForumComment
            {
                PostId = postId,
                UserId = userId.Value,
                Content = content,
                IsAnonymous = isAnonymous,
                CreatedAt = DateTime.UtcNow
            };

            _db.ForumComments.Add(comment);
            await _db.SaveChangesAsync();

            return RedirectToAction("Details", new { id = postId });
        }

        // POST: /Forum/Upvote/5
        [HttpPost]
        public async Task<IActionResult> Upvote(int id)
        {
            var post = await _db.ForumPosts.FindAsync(id);
            if (post != null)
            {
                post.Upvotes++;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Details", new { id });
        }
    }
}
